import './App.css'
import PersonInfo from './components/PersonInfo'
import { type Person, persons } from './Models/Person'
function App() {


  return (
    <>
     <PersonInfo person={persons[0]}/>
     <PersonInfo person={persons[1]}/>
    </>
  )
}

export default App
