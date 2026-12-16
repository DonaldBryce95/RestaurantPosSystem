import { useEffect, useState } from "react"
import { useNavigate } from "react-router-dom"
import './AdminCategories.css'

type Category = {
  categoryId: number
  categoryName: string
}

function AdminCategories() {
  const [categories, setCategories] = useState<Category[]>([])
  const [categoryError, setCategoryError] = useState("")

  const navigate = useNavigate()

  useEffect(() => {
    const getCategories = async () => {
      const token = localStorage.getItem("token")
      setCategoryError("")
      try
      {
        const response = await fetch(`http://localhost:5056/api/menu/categories`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setCategoryError("Unable to get categories.")
          return
        }

        const data = await response.json()

        setCategories(data)
      }
      catch 
      {
        setCategoryError("Unable to connect to server.")
      }
    }
    getCategories()
  }, [])
  const handleDelete = async (categoryId: number) => {
    setCategoryError("")

    if (!window.confirm("Are you sure you want to delete this category?"))
    {
      return
    }

    const token = localStorage.getItem("token")

    try
    {
      const response = await fetch(`http://localhost:5056/api/admin/categories/${categoryId}`, {
        method: "DELETE",
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

      if(response.status === 409)
      {
        setCategoryError("Cannot delete a category that contains menu items.")
        return
      }

      if(response.status === 404)
      {
        setCategoryError("Category not found.")
        return
      }

      if(!response.ok)
      {
        setCategoryError("Unable to delete category.")
        return
      }

      setCategories(prevCategories =>
        prevCategories.filter(category => category.categoryId !== categoryId)
      )
    }
    catch 
    {
      setCategoryError("Unable to connect to server.")
    }
  }
  return (
    <div className="admin-categories-page">
      {categoryError && <p>{categoryError}</p>}
      <div className="admin-categories-header">
        <h1>Categories</h1>

        <button onClick={() => navigate("/admin-categories/add")}>
          + Add Category
        </button>
      </div>
      <table>
        <thead>
          <tr>
            <th>Category Name</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {categories.length === 0 ? (
            <tr>
              <td colSpan={2}>No categories found.</td>
            </tr>
          ) : (
            categories.map(category => (
              <tr key={category.categoryId}>
                <td>{category.categoryName}</td>
                <td>
                  <button onClick={() => navigate(`/admin-categories/edit/${category.categoryId}`)}>
                    Edit
                  </button>
                  <button onClick={() => handleDelete(category.categoryId)}>
                    Delete
                  </button>
                </td>
              </tr>
            ))
          )}
        </tbody>
    </table>
    </div>
  )
}

export default AdminCategories