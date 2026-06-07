import { useEffect, useState } from 'react';

const API_BASE = 'https://localhost:7019/api';

const emptyProduct = { id: null, name: '', price: '', categoryId: '' };
const emptyCategory = { id: null, name: '' };

export default function App() {
  const [page, setPage] = useState('products');
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [productForm, setProductForm] = useState(emptyProduct);
  const [categoryForm, setCategoryForm] = useState(emptyCategory);
  const [error, setError] = useState('');

  useEffect(() => {
    loadData();
  }, []);

  async function request(url, options = {}) {
    const response = await fetch(url, {
      headers: { 'Content-Type': 'application/json' },
      ...options
    });

    if (!response.ok) {
      const message = await response.text();
      throw new Error(message || 'API request failed');
    }

    if (response.status === 204) {
      return null;
    }

    return response.json();
  }

  async function loadData() {
    try {
      setError('');
      const [loadedProducts, loadedCategories] = await Promise.all([
        request(`${API_BASE}/products`),
        request(`${API_BASE}/categories`)
      ]);
      setProducts(loadedProducts);
      setCategories(loadedCategories);
    } catch {
      setError('Kunde inte hämta data från API:t. Kontrollera att backend körs.');
    }
  }

  async function saveProduct(event) {
    event.preventDefault();

    try {
      setError('');
      const body = JSON.stringify({
        name: productForm.name,
        price: Number(productForm.price),
        categoryId: Number(productForm.categoryId)
      });

      if (productForm.id) {
        await request(`${API_BASE}/products/${productForm.id}`, { method: 'PUT', body });
      } else {
        await request(`${API_BASE}/products`, { method: 'POST', body });
      }

      setProductForm(emptyProduct);
      await loadData();
    } catch (error) {
      setError(error.message);
    }
  }

  async function deleteProduct(id) {
    try {
      setError('');
      await request(`${API_BASE}/products/${id}`, { method: 'DELETE' });
      await loadData();
    } catch (error) {
      setError(error.message);
    }
  }

  async function saveCategory(event) {
    event.preventDefault();

    try {
      setError('');
      const body = JSON.stringify({ name: categoryForm.name });

      if (categoryForm.id) {
        await request(`${API_BASE}/categories/${categoryForm.id}`, { method: 'PUT', body });
      } else {
        await request(`${API_BASE}/categories`, { method: 'POST', body });
      }

      setCategoryForm(emptyCategory);
      await loadData();
    } catch (error) {
      setError(error.message);
    }
  }

  async function deleteCategory(id) {
    try {
      setError('');
      await request(`${API_BASE}/categories/${id}`, { method: 'DELETE' });
      await loadData();
    } catch (error) {
      setError(error.message);
    }
  }

  return (
    <main>
      <h1>GameStore</h1>

      <nav>
        <button onClick={() => setPage('products')}>Products</button>
        <button onClick={() => setPage('categories')}>Categories</button>
        <button onClick={loadData}>Reload</button>
      </nav>

      {error && <div className="error">{error}</div>}

      {page === 'products' ? (
        <section>
          <h2>Products</h2>

          <form onSubmit={saveProduct}>
            <input
              placeholder="Product name"
              value={productForm.name}
              onChange={(e) => setProductForm({ ...productForm, name: e.target.value })}
            />
            <input
              type="number"
              placeholder="Price"
              value={productForm.price}
              onChange={(e) => setProductForm({ ...productForm, price: e.target.value })}
            />
            <select
              value={productForm.categoryId}
              onChange={(e) => setProductForm({ ...productForm, categoryId: e.target.value })}
            >
              <option value="">Choose category</option>
              {categories.map((category) => (
                <option key={category.id} value={category.id}>{category.name}</option>
              ))}
            </select>
            <button type="submit">{productForm.id ? 'Update' : 'Create'}</button>
            <button type="button" onClick={() => setProductForm(emptyProduct)}>Clear</button>
          </form>

          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Price</th>
                <th>Category</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {products.map((product) => (
                <tr key={product.id}>
                  <td>{product.name}</td>
                  <td>{product.price} kr</td>
                  <td>{product.categoryName}</td>
                  <td>
                    <button onClick={() => setProductForm(product)}>Edit</button>{' '}
                    <button onClick={() => deleteProduct(product.id)}>Delete</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      ) : (
        <section>
          <h2>Categories</h2>

          <form onSubmit={saveCategory}>
            <input
              placeholder="Category name"
              value={categoryForm.name}
              onChange={(e) => setCategoryForm({ ...categoryForm, name: e.target.value })}
            />
            <button type="submit">{categoryForm.id ? 'Update' : 'Create'}</button>
            <button type="button" onClick={() => setCategoryForm(emptyCategory)}>Clear</button>
          </form>

          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {categories.map((category) => (
                <tr key={category.id}>
                  <td>{category.name}</td>
                  <td>
                    <button onClick={() => setCategoryForm(category)}>Edit</button>{' '}
                    <button onClick={() => deleteCategory(category.id)}>Delete</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      )}
    </main>
  );
}
