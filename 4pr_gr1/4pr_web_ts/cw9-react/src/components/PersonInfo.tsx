import type { Person } from "../Models/Person"
import personPng from './assert/person.png';

type Props = {
    person:Person
}

const PersonInfo = (props: Props) => {
  return (
    <div className="person">
        <h4>{props.person.firstname} {props.person.lastname}</h4>
    </div>
  )
}

export default PersonInfo