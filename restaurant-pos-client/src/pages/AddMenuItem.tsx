import { useState, useEffect } from "react"
import { useNavigate } from "react-router-dom"
import './AddMenuItem.css'

type Category = {
  categoryId: number
  categoryName: string
}

function AddMenuItem() {
  const navigate = useNavigate()

  const [menuItemName, setMenuItemName] = useState("")
  const [description, setDescription] = useState("")
  const [unitPrice, setUnitPrice] = useState(0)

  const [categoryError, setCategoryError] = useState("")
  const [categories, setCategories] = useState<Category[]>([])
  const [categoryId, setCategoryId] = useState(0)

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

  const handleSubmit = async () => {
    setCategoryError("")

    if (!menuItemName.trim() || !description.trim()) {
      setCategoryError("Name and description are required.")
      return
    }

    if (unitPrice <= 0) {
      setCategoryError("Price must be greater than zero.")
      return
    }

    if (categoryId <= 0) {
      setCategoryError("Please select a category.")
      return
    }

    const newMenuItem = {
      menuItemName: menuItemName.trim(),
      description: description.trim(),
      unitPrice,
      categoryId
    }

    const token = localStorage.getItem("token")

    try 
    {
      const response = await fetch(`http://localhost:5056/api/admin/menuItems`, {
        method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`
          },
          body: JSON.stringify(newMenuItem)
        })

      if(!response.ok)
      {
        setCategoryError("Unable to create menu item.")
        return
      }

      navigate("/admin-menuitems")
    }
    catch
    {
      setCategoryError("Unable to connect to server.")
    }
  }

  return (
    <div className="add-menuitem-page">
      <h1>Add Menu Item</h1>

      {categoryError && <p>{categoryError}</p>}

      <div className="add-menuitem-card">
        <div className="add-menuitem-field">
          <label htmlFor="menuItemName">Menu Item Name</label>
          <input
            id="menuItemName"
            type="text"
            value={menuItemName}
            onChange={(e) => setMenuItemName(e.target.value)}
          />
        </div>

        <div className="add-menuitem-field">
          <label htmlFor="description">Description</label>
          <textarea
            id="description"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />
        </div>

        <div className="add-menuitem-field">
          <label htmlFor="unitPrice">Unit Price</label>
          <input
            id="unitPrice"
            type="number"
            value={unitPrice}
            onChange={(e) => setUnitPrice(Number(e.target.value))}
          />
        </div>

        <div className="add-menuitem-field">
          <label htmlFor="categoryId">Category</label>
          <select
            id="categoryId"
            value={categoryId}
            onChange={(e) => setCategoryId(Number(e.target.value))}
          >
            <option value={0}>Select a category</option>

            {categories.map(category => (
              <option key={category.categoryId} value={category.categoryId}>
                {category.categoryName}
              </option>
            ))}
          </select>
        </div>
        <button type="button" onClick={handleSubmit}>
          Add Menu Item
        </button>
      </div>
    </div>
  )
}

export default AddMenuItem