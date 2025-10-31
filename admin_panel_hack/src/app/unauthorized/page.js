import "./page.css";

const Unauthorized = () => (
    <div className="o-404">
        <h1 className="a-title">403</h1>
        <p className="a-message">
            You came to the wrong neighborhood
        </p>
        <div className="o-cat">
            <div className="m-ears">
            <div className="m-ear -right"></div>
            <div className="m-ear -left"></div>

            </div>
            <div className="m-face">
            <div className="m-eyes">
                <div className="m-eye -left">
                <div className="a-eyePupil"></div>
                </div>
                <div className="m-eye -right">
                <div className="a-eyePupil"></div>
                </div>
            </div>
            <div className="m-nose"></div>
            </div>

        </div>
    </div>
);

export default Unauthorized;