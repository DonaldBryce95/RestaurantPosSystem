import { Link } from 'react-router-dom'
import './NavBar.css'

function NavBar() {
  return (
    <nav>
      <Link to={"/"}>Floor Plan</Link>
      <Link to={"/"}>Orders</Link>
      <Link to={"/kitchen"}>Kitchen</Link>
      <Link to={"/"}>Menu</Link>
      <Link to={"/bar"}>Bar</Link>
    </nav>
  )
}

export default NavBar