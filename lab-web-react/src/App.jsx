import { useEffect, useState } from 'react'

const productsUrl = '/api/ApiProducts'
const pageSize = 2

function pageUrl(skip) {
  return `${productsUrl}?skip=${skip}&limit=${pageSize}`
}

export default function App() {
  const [url, setUrl] = useState(pageUrl(0))
  const [page, setPage] = useState(null)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const controller = new AbortController()

    async function loadProducts() {
      setLoading(true)
      setError('')

      try {
        const response = await fetch(url, { signal: controller.signal })
        if (!response.ok) throw new Error(`HTTP ${response.status}`)

        const result = await response.json()
        if (!Array.isArray(result.items)) {
          throw new Error('API має повернути список у полі items')
        }

        setPage(result)
      } catch (err) {
        if (!controller.signal.aborted) setError(err.message)
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }

    loadProducts()
    return () => controller.abort()
  }, [url])

  return (
    <main>
      <h1>Каталог товарів</h1>

      {loading && <p role="status">Завантаження…</p>}
      {error && <p role="alert">Помилка завантаження: {error}</p>}

      {!loading && !error && page && (
        <>
          {page.items.length === 0 && <p>Товарів поки немає.</p>}

          <div className="catalog">
            {page.items.map(product => (
              <article key={product.id}>
                {product.imageUrl && (
                  <img src={product.imageUrl} alt={product.title} />
                )}
                <h2>{product.title}</h2>
                {product.description && <p>{product.description}</p>}
              </article>
            ))}
          </div>

          <nav aria-label="Пагінація">
            <button
              disabled={page.skip === 0}
              onClick={() => setUrl(pageUrl(Math.max(0, page.skip - pageSize)))}
            >
              Назад
            </button>
            <span>Сторінка {Math.floor(page.skip / pageSize) + 1}</span>
            <button
              disabled={!page.nextLink}
              onClick={() => setUrl(page.nextLink)}
            >
              Далі
            </button>
          </nav>
        </>
      )}
    </main>
  )
}