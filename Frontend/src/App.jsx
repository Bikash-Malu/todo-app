import { useEffect, useState } from 'react'

const API = `${import.meta.env.VITE_API_URL}/api/todos`

export default function App() {
  const [todos, setTodos] = useState([])
  const [title, setTitle] = useState('')
  const [error, setError] = useState('')

  const load = async () => {
    try {
      const res = await fetch(API)
      if (!res.ok) throw new Error(`HTTP ${res.status}`)
      setTodos(await res.json())
      setError('')
    } catch (e) {
      setError(`Could not reach the API: ${e.message}`)
    }
  }

  useEffect(() => { load() }, [])

  const add = async (e) => {
    e.preventDefault()
    if (!title.trim()) return
    await fetch(API, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ title }),
    })
    setTitle('')
    load()
  }

  const toggle = async (t) => {
    await fetch(`${API}/${t.id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ ...t, isCompleted: !t.isCompleted }),
    })
    load()
  }

  const remove = async (id) => {
    await fetch(`${API}/${id}`, { method: 'DELETE' })
    load()
  }

  return (
    <main className="app">
      <h1>Todo App</h1>
      <form onSubmit={add}>
        <input value={title} onChange={(e) => setTitle(e.target.value)} placeholder="What needs doing?" />
        <button type="submit">Add</button>
      </form>
      {error && <p className="error">{error}</p>}
      <ul>
        {todos.map((t) => (
          <li key={t.id}>
            <label className={t.isCompleted ? 'done' : ''}>
              <input type="checkbox" checked={t.isCompleted} onChange={() => toggle(t)} />
              {t.title}
            </label>
            <button className="del" onClick={() => remove(t.id)}>Delete</button>
          </li>
        ))}
      </ul>
    </main>
  )
}
