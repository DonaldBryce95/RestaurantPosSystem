import { useEffect, useState } from "react"
import { useParams, useNavigate } from "react-router-dom"
import './EditInventoryItem.css'

type InventoryItem = {
  inventoryItemId: number
  menuItemId: number
  stockQuantity: number
  menuItemName: string
  description: string
  unitPrice: number 
}

function EditInventoryItem() {
  const [inventoryItem, setInventoryItem] = useState<InventoryItem | null>(null)
  const [inventoryItemError, setInventoryItemError] = useState("")
  const { inventoryItemId } = useParams()

  const navigate = useNavigate()

  const [menuItemName, setMenuItemName] = useState("")
  const [description, setDescription] = useState("")
  const [unitPrice, setUnitPrice] = useState(0)
  const [stockQuantity, setStockQuantity] = useState(0)

  useEffect(() => {
    const getInventoryItem = async () => {
      const token = localStorage.getItem("token")
      setInventoryItemError("")
      if (!inventoryItemId) return
      try
      {
        const response = await fetch(`http://localhost:5056/api/admin/inventoryItems/${inventoryItemId}`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setInventoryItemError("Unable to get inventory item.")
          return
        }

        const data = await response.json()

        setInventoryItem(data)

        setMenuItemName(data.menuItemName)
        setDescription(data.description)
        setUnitPrice(data.unitPrice)
        setStockQuantity(data.stockQuantity)
      }
      catch
      {
        setInventoryItemError("Unable to connect to server.")
      }
    }
    getInventoryItem()

  }, [inventoryItemId])

  const handleUpdate = async () => {
    setInventoryItemError("")

    if (!inventoryItemId) {
      setInventoryItemError("Invalid inventory item ID.")
      return
    }

    if (!menuItemName.trim() || !description.trim()) {
      setInventoryItemError("Name and description are required.")
      return
    }

    if (unitPrice <= 0) {
      setInventoryItemError("Price must be greater than zero.")
      return
    }

    if (stockQuantity < 0) {
      setInventoryItemError("Stock quantity cannot be negative.")
      return
    }

    const updatedItem = {
      menuItemName: menuItemName.trim(),
      description: description.trim(),
      unitPrice,
      stockQuantity
    }
    try 
    {
      const response = await fetch(`http://localhost:5056/api/admin/inventoryItems/${inventoryItemId}`, {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${localStorage.getItem("token")}`
        },
        body: JSON.stringify(updatedItem)
      })

      if(!response.ok)
      {
        setInventoryItemError("Unable to update inventory item.")
        return
      }

      navigate("/admin-menuitems")
    }
    catch 
    {
      setInventoryItemError("Unable to connect to server.")
    }
  }

  return (
    <div className="edit-inventory-page">
      {inventoryItemError && <p>{inventoryItemError}</p>}

      <h1>Edit Inventory Item</h1>

      {inventoryItem && (
        <div className="edit-inventory-card">
          <h2>{menuItemName}</h2>

          <div className="edit-inventory-field">
            <label htmlFor="menuItemName">Menu Item Name</label>
            <input
              id="menuItemName"
              type="text"
              value={menuItemName}
              onChange={(e) => setMenuItemName(e.target.value)}
            />
          </div>

          <div className="edit-inventory-field">
            <label htmlFor="description">Description</label>
            <textarea
              id="description"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
            />
          </div>

          <div className="edit-inventory-row">
            <div className="edit-inventory-field">
              <label htmlFor="unitPrice">Unit Price</label>
              <input
                id="unitPrice"
                type="number"
                value={unitPrice}
                onChange={(e) => setUnitPrice(Number(e.target.value))}
              />
            </div>

            <div className="edit-inventory-field">
              <label htmlFor="stockQuantity">Stock Quantity</label>
              <input
                id="stockQuantity"
                type="number"
                value={stockQuantity}
                onChange={(e) => setStockQuantity(Number(e.target.value))}
              />
            </div>
          </div>
          <div className="edit-inventory-actions">
            <button 
              onClick={() => navigate(`/admin-menuitems`)} 
              type="button">
                Back to Items
            </button>
            <button 
              onClick={handleUpdate} 
              type="button">
                Update Item
            </button>
          </div>
        </div>
      )}      
    </div>
  )
}

export default EditInventoryItem