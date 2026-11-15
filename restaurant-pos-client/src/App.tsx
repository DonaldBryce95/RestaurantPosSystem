import { BrowserRouter, Routes, Route } from "react-router-dom"
import FloorPlan from "./pages/FloorPlan";
import NavBar from "./components/NavBar";
import Menu from "./pages/Menu";
import Kitchen from "./pages/Kitchen";
import Bar from "./pages/Bar";


function App() {
  return (
    <BrowserRouter>
    <NavBar />
    
    <Routes>
      <Route path='/' element={<FloorPlan />} />
      <Route path='/menu/:tableId' element={<Menu />} />
      <Route path='/kitchen' element={<Kitchen />} />
      <Route path='/bar' element={<Bar />} />
    </Routes>
    </BrowserRouter>
  )
}

export default App