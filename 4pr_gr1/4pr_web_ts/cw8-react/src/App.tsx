import './App.css'
import { First } from './components/First'
import Square from './components/Square'

function App() {
  

  return (
    <>    
      <First content='adasdsa as dada' />
      <First content='dddd' myColor='red' />
      <First content='hhh' myColor='#347832' />
      <First content='444444'/>   

      <Square width={200} background='green' /> 
      <Square width={50} background='yellow' /> 
    </>
  )
}

export default App
