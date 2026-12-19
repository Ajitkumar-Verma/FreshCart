import { useEffect, useMemo, useRef, useState } from "react";
import { Button } from "../Button";
import { translate } from "../../translations";
import { profilePicturePolicy } from "../../config/profilePicture";
import {
  clampCropPosition,
  croppedProfileFile,
  drawSquareCrop,
  squareCrop,
} from "../../utils/cropImage";

const centered = { x: 0.5, y: 0.5 };
export function ProfilePictureCropper({ file, onComplete, onCancel }) {
  const canvas = useRef(null),
    drag = useRef(null),
    revision = useRef(0);
  const [image, setImage] = useState(null),
    [loading, setLoading] = useState(true);
  const [position, setPosition] = useState(centered),
    [zoom, setZoom] = useState(1);
  const [working, setWorking] = useState(false),
    [error, setError] = useState("");
  useEffect(() => {
    const current = ++revision.current,
      url = URL.createObjectURL(file),
      source = new Image();
    setImage(null);
    setLoading(true);
    setError("");
    setPosition(centered);
    setZoom(1);
    source.onload = () => {
      if (current !== revision.current) return;
      if (
        !source.naturalWidth ||
        !source.naturalHeight ||
        source.naturalWidth * source.naturalHeight >
          profilePicturePolicy.maximumPixels
      )
        setError(translate("acct.crop.tooLarge"));
      else setImage(source);
      setLoading(false);
    };
    source.onerror = () => {
      if (current === revision.current) {
        setError(
          translate("acct.crop.openFailed"),
        );
        setLoading(false);
      }
    };
    source.src = url;
    return () => {
      revision.current++;
      drag.current = null;
      source.onload = null;
      source.onerror = null;
      URL.revokeObjectURL(url);
    };
  }, [file]);
  const crop = useMemo(
    () =>
      image
        ? squareCrop(image.naturalWidth, image.naturalHeight, zoom, position)
        : null,
    [image, zoom, position],
  );
  useEffect(() => {
    if (crop && canvas.current) {
      try {
        drawSquareCrop(canvas.current, image, crop);
      } catch (exception) {
        setError(exception.message);
      }
    }
  }, [image, crop]);
  const finish = async () => {
    if (!crop || !canvas.current || working) return;
    const current = revision.current;
    setWorking(true);
    setError("");
    try {
      drawSquareCrop(canvas.current, image, crop);
      const result = await croppedProfileFile(canvas.current);
      if (current === revision.current) onComplete(result);
    } catch (exception) {
      if (current === revision.current) setError(exception.message);
    } finally {
      if (current === revision.current) setWorking(false);
    }
  };
  const pointerDown = (event) => {
    if (!crop || working || event.button !== 0) return;
    event.preventDefault();
    event.currentTarget.setPointerCapture(event.pointerId);
    drag.current = {
      clientX: event.clientX,
      clientY: event.clientY,
      position,
      crop,
      size: event.currentTarget.getBoundingClientRect().width,
    };
  };
  const pointerMove = (event) => {
    const start = drag.current;
    if (!start || !image || working) return;
    const horizontal = image.naturalWidth - start.crop.width,
      vertical = image.naturalHeight - start.crop.height;
    setPosition({
      x:
        horizontal > 0
          ? clampCropPosition(
              start.position.x -
                ((event.clientX - start.clientX) * start.crop.width) /
                  start.size /
                  horizontal,
            )
          : 0.5,
      y:
        vertical > 0
          ? clampCropPosition(
              start.position.y -
                ((event.clientY - start.clientY) * start.crop.height) /
                  start.size /
                  vertical,
            )
          : 0.5,
    });
  };
  return (
    <section className="profile-crop-editor" aria-label={translate("acct.crop.title")}>
      <h3>{translate("acct.crop.heading")}</h3>
      <p className="muted">
        {translate("acct.crop.help")}
      </p>
      {loading && <p role="status">{translate("acct.crop.opening")}</p>}
      {image && (
        <div className="profile-crop-layout">
          <div
            className="profile-crop-viewport"
            role="group"
            aria-label={translate("acct.crop.area")}
            tabIndex={0}
            onPointerDown={pointerDown}
            onPointerMove={pointerMove}
            onPointerUp={() => {
              drag.current = null;
            }}
            onPointerCancel={() => {
              drag.current = null;
            }}
            onLostPointerCapture={() => {
              drag.current = null;
            }}
            onKeyDown={(event) => {
              if (
                working ||
                !["ArrowLeft", "ArrowRight", "ArrowUp", "ArrowDown"].includes(
                  event.key,
                )
              )
                return;
              event.preventDefault();
              const step = event.shiftKey ? 0.05 : 0.01;
              setPosition((current) => ({
                x: clampCropPosition(
                  current.x +
                    (event.key === "ArrowRight"
                      ? step
                      : event.key === "ArrowLeft"
                        ? -step
                        : 0),
                ),
                y: clampCropPosition(
                  current.y +
                    (event.key === "ArrowDown"
                      ? step
                      : event.key === "ArrowUp"
                        ? -step
                        : 0),
                ),
              }));
            }}
          >
            <canvas
              ref={canvas}
              width={profilePicturePolicy.outputSize}
              height={profilePicturePolicy.outputSize}
              aria-hidden="true"
            />
            <span className="profile-crop-mask" aria-hidden="true" />
          </div>
          <fieldset
            className="dialog-fieldset profile-crop-controls"
            disabled={working}
          >
            <label>
              {translate("acct.crop.zoom")} <output>{Number(zoom).toFixed(1)}×</output>
              <input
                aria-label={translate("acct.crop.zoom")}
                type="range"
                min="1"
                max={profilePicturePolicy.maximumZoom}
                step="0.05"
                value={zoom}
                onChange={(event) => setZoom(Number(event.target.value))}
              />
            </label>
            <label>
              {translate("acct.crop.horizontal")}
              <input
                aria-label={translate("acct.crop.horizontal")}
                type="range"
                min="0"
                max="1"
                step="0.01"
                value={position.x}
                disabled={image.naturalWidth <= (crop?.width || 0)}
                onChange={(event) =>
                  setPosition({ ...position, x: Number(event.target.value) })
                }
              />
            </label>
            <label>
              {translate("acct.crop.vertical")}
              <input
                aria-label={translate("acct.crop.vertical")}
                type="range"
                min="0"
                max="1"
                step="0.01"
                value={position.y}
                disabled={image.naturalHeight <= (crop?.height || 0)}
                onChange={(event) =>
                  setPosition({ ...position, y: Number(event.target.value) })
                }
              />
            </label>
            <p className="muted">{translate("acct.crop.saved")}</p>
            <Button
              type="button"
              variant="secondary"
              onClick={() => {
                setZoom(1);
                setPosition(centered);
                setError("");
              }}
            >
              {translate("acct.crop.reset")}
            </Button>
          </fieldset>
        </div>
      )}
      {error && (
        <p role="alert" className="field__error">
          {error}
        </p>
      )}
      <div className="workflow-actions">
        <Button
          type="button"
          disabled={!image || loading || working || Boolean(error)}
          onClick={finish}
        >
          {working ? translate("acct.crop.preparing") : translate("acct.crop.use")}
        </Button>
        <Button
          type="button"
          variant="secondary"
          disabled={working}
          onClick={onCancel}
        >
          {translate("acct.crop.cancel")}
        </Button>
      </div>
    </section>
  );
}
