type Props = {
  width: number;
  background: string;
};

const Square = (props: Props) => {
  return (
    <div
      style={{
        width: props.width + "px",
        height: props.width + "px",
        backgroundColor: props.background,
      }}
    >
      Square
    </div>
  );
};

export default Square;
