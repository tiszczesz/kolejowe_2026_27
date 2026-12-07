
type FirstProps = {
   content:string;
   myColor?:string;
}

export function First(props:FirstProps){
    return (
        <>
         <div style={{
            color:props.myColor
         }}>{props.content}</div>
         <hr />
        </>
    );
}