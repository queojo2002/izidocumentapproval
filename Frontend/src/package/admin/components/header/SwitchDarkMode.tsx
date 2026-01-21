import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import "./SwitchDarkMode.css";

function _SwitchDarkMode() {
  return (
    <div className="SwitchDarkMode">
      <label className="plane-switch">
        <input
          defaultChecked={JSON.parse(localStorage.getItem("setting") || "")?.darkMode || false}
          type="checkbox"
          onChange={(e) => {
            const checked = e.target.checked;
            const setting = JSON.parse(localStorage.getItem("setting") || "");
            setting.darkMode = checked;
            localStorage.setItem("setting", JSON.stringify(setting));
            window.location.reload();
          }}
        />
        <div>
          <div>
            <svg
              xmlns="http://www.w3.org/2000/svg"
              xmlnsXlink="http://www.w3.org/1999/xlink"
              version="1.1"
              width="256"
              height="256"
              viewBox="0 0 256 256"
              xmlSpace="preserve"
            >
              <g
                style={{
                  stroke: "none",
                  strokeWidth: "0",
                  strokeDasharray: "none",
                  strokeLinecap: "butt",
                  strokeLinejoin: "miter",
                  strokeMiterlimit: "10",
                  fill: "none",
                  fillRule: "nonzero",
                  opacity: "1"
                }}
                transform="translate(1.4065934065934016 1.4065934065934016) scale(2.81 2.81)"
              >
                <path
                  d="M 87.823 60.7 c -0.463 -0.423 -1.142 -0.506 -1.695 -0.214 c -15.834 8.398 -35.266 2.812 -44.232 -12.718 c -8.966 -15.53 -4.09 -35.149 11.101 -44.665 c 0.531 -0.332 0.796 -0.963 0.661 -1.574 c -0.134 -0.612 -0.638 -1.074 -1.259 -1.153 c -9.843 -1.265 -19.59 0.692 -28.193 5.66 C 13.8 12.041 6.356 21.743 3.246 33.35 S 1.732 57.08 7.741 67.487 c 6.008 10.407 15.709 17.851 27.316 20.961 C 38.933 89.486 42.866 90 46.774 90 c 7.795 0 15.489 -2.044 22.42 -6.046 c 8.601 -4.966 15.171 -12.43 18.997 -21.586 C 88.433 61.79 88.285 61.123 87.823 60.7 z"
                  style={{
                    stroke: "none",
                    strokeWidth: "1",
                    strokeDasharray: "none",
                    strokeLinecap: "butt",
                    strokeLinejoin: "miter",
                    strokeMiterlimit: "10",
                    fill: "rgb(0,0,0)",
                    fillRule: "nonzero",
                    opacity: "1"
                  }}
                  transform=" matrix(1 0 0 1 0 0) "
                  strokeLinecap="round"
                />
              </g>
            </svg>
          </div>
          <span className="street-middle"></span>
          <span className="cloud"></span>
          <span className="cloud two"></span>
        </div>
      </label>
    </div>
  );
}

export const SwitchDarkMode = WithErrorBoundaryCustom(_SwitchDarkMode);
