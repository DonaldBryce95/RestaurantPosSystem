import { useEffect, useState } from "react"
import { useParams, useNavigate } from "react-router-dom"
import './EditCategory.css'

type Category = {
  categoryId: number
  categoryName: string
}

function EditCategory() {
  const [category, setCategory] = useState<Category | null>(null)
  const [categoryError, setCategoryError] = useState("")

  const { categoryId } = useParams() 

  const navigate = useNavigate()

  const [categoryName, setCategoryName] = useState("")

  useEffect(() => {
    const getCategory = async () => {
      const token = localStorage.getItem("token")
      setCategoryError("")
      if (!categoryId) return
      try
      {
        const response = await fetch(`http://localhost:5056/api/admin/categories/${categoryId}`, {
          headers: {
           Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setCategoryError("Unable to get category.")
          return
        }

        const data = await response.json()

        setCategory(data)
        setCategoryName(data.categoryName)
      }
      catch 
      {
        setCategoryError("Unable to connect to server.")
      }
    }

    getCategory()
  }, [categoryId])

    const handleUpdate = async () => {
      setCategoryError("")

      if (!categoryId) {
        setCategoryError("Invalid category ID.")
        return
      }

      if (!categoryName.trim()) {
        setCategoryError("Category name is required.")
        return
      }
      const updatedCategory = {
        categoryName: categoryName.trim()
      }
    try 
    {
      const response = await fetch(`http://localhost:5056/api/admin/categories/${categoryId}`, {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${localStorage.getItem("token")}`
        },
        body: JSON.stringify(updatedCategory)
      })

      if(!response.ok)
      {
        setCategoryError("Unable to update category")
        return
      }

      navigate("/admin-categories")
    }
    catch 
    {
      setCategoryError("Unable to connect to server.")
    }
  }
  return (
    <div className="edit-category-page">
      {categoryError && <p>{categoryError}</p>}

      <h1>Edit Category</h1>

      {category && (
        <div className="edit-category-card">
          <h2>{categoryName}</h2>
          
          <div className="edit-category-field">
            <label htmlFor="categoryName">Category Name</label>
            <input
              id="categoryName"
              type="text"
              value={categoryName}
              onChange={(e) => setCategoryName(e.target.value)}
            />
          </div>
          <div className="edit-category-actions">
            <button 
              onClick={() => navigate(`/admin-categories`)} 
              type="button">
                Back to Categories
            </button>
            <button 
              onClick={handleUpdate} 
              type="button">
                Update Category
            </button>
          </div>
        </div>
      )
    }
    </div>
  )
}
export default EditCategory