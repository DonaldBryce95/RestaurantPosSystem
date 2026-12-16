import { useState } from "react"
import { useNavigate } from "react-router-dom"
import './AddCategory.css'

function AddCategory() {
  const [categoryError, setCategoryError] = useState("")
  const [categoryName, setCategoryName] = useState("")

  const navigate = useNavigate()

    const handleCreate = async () => {
    setCategoryError("")

    const token = localStorage.getItem("token")

    if (!categoryName.trim()) {
      setCategoryError("Category name is required.")
      return
    }

    const newCategory = {
      categoryName: categoryName.trim()
    }

    try 
    {
      const response = await fetch(`http://localhost:5056/api/admin/categories`, {
        method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`
          },
          body: JSON.stringify(newCategory)
        })

      if(!response.ok)
      {
        setCategoryError("Unable to create category.")
        return
      }

      navigate("/admin-categories")
    }
    catch
    {
      setCategoryError("Unable to connect to server.")
    }
  }
  return(
  <div className="add-menuitem-page">
    <h1>Add Category</h1>

    {categoryError && <p>{categoryError}</p>}

    <div className="add-category-card">
      <div className="add-category-field">
        <label htmlFor="categoryName">Category Name</label>
        <input
          id="categoryName"
          type="text"
          value={categoryName}
          onChange={(e) => setCategoryName(e.target.value)}
        />
      </div>
      <button type="button" onClick={handleCreate}>
        Add Category
      </button>
    </div>
  </div>
  )
}

export default AddCategory