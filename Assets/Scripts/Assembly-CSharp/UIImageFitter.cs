using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UIImageFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
	public enum ERatioMode
	{
		WidthControlsHeight = 0,
		HeightControlsWidth = 1
	}

	public enum ETargetType
	{
		Sprite = 0,
		Texture = 1,
		Custom = 2
	}

	private DrivenRectTransformTracker __Tracker;

	private ERatioMode __RatioMode;

	[SerializeField]
	private ETargetType __TargetType;

	[SerializeField]
	private Vector2 __CustomSize = new Vector2(100f, 100f);

	[NonSerialized]
	private RectTransform __CurrentTransform;

	private Image __CurrentImage;

	public ETargetType TargetType
	{
		get
		{
			return __TargetType;
		}
		set
		{
			ETargetType _TargetType = __TargetType;
			__TargetType = value;
			if (__TargetType != _TargetType)
			{
				SetDirty();
			}
		}
	}

	public Vector2 CustomSize
	{
		get
		{
			return __CustomSize;
		}
		set
		{
			__CustomSize = value;
		}
	}

	public RectTransform CurrentTransform
	{
		get
		{
			if (__CurrentTransform == null)
			{
				__CurrentTransform = GetComponent<RectTransform>();
			}
			return __CurrentTransform;
		}
	}

	public Image CurrentImage
	{
		get
		{
			if (__CurrentImage == null)
			{
				__CurrentImage = GetComponent<Image>();
			}
			return __CurrentImage;
		}
	}

	public Texture TargetTexture
	{
		get
		{
			if (__CurrentImage == null)
			{
				return null;
			}
			return __CurrentImage.mainTexture;
		}
	}

	public Sprite TargetSprite
	{
		get
		{
			if (CurrentImage == null)
			{
				return null;
			}
			return __CurrentImage.sprite;
		}
	}

	public float TargetRatio
	{
		get
		{
			switch (TargetType)
			{
			case ETargetType.Texture:
				if (TargetTexture == null || TargetTexture.width * TargetTexture.height <= 0)
				{
					return -1f;
				}
				return (float)TargetTexture.width / (float)TargetTexture.height;
			case ETargetType.Sprite:
				if (TargetSprite == null || TargetSprite.rect.width * TargetSprite.rect.height <= 0f)
				{
					return -1f;
				}
				return TargetSprite.rect.width / TargetSprite.rect.height;
			case ETargetType.Custom:
				if (CustomSize.x * CustomSize.y <= 0f)
				{
					return -1f;
				}
				return CustomSize.x / CustomSize.y;
			default:
				return -1f;
			}
		}
	}

	protected UIImageFitter()
	{
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		SetDirty();
	}

	protected override void OnDisable()
	{
		LayoutRebuilder.MarkLayoutForRebuild(CurrentTransform);
		base.OnDisable();
	}

	protected void SetDirty()
	{
		if (IsActive())
		{
			FitToTarget();
		}
	}

	protected override void OnRectTransformDimensionsChange()
	{
		FitToTarget();
	}

	public void FitToTarget()
	{
		if (!IsActive())
		{
			return;
		}
		Vector2 zero = Vector2.zero;
		Vector2 anchorSize;
		if (!GetAnchorsSize(out anchorSize) || anchorSize.sqrMagnitude < 0f || TargetRatio <= 0f)
		{
			return;
		}
		Vector2 size = CurrentTransform.rect.size;
		float anchorRatio = anchorSize.x / ((!(anchorSize.y > 0f)) ? 1f : anchorSize.y);
		float a = size.x / ((!(size.y > 0f)) ? 1f : size.y);
		UpdateRatioMode(anchorSize, anchorRatio);
		if (!Mathf.Approximately(size[(int)__RatioMode], anchorSize[(int)__RatioMode]) || !Mathf.Approximately(a, TargetRatio))
		{
			switch (__RatioMode)
			{
			case ERatioMode.HeightControlsWidth:
				zero.x = GetAnchoredDeltaSize(anchorSize.y * TargetRatio, anchorSize, 0);
				CurrentTransform.sizeDelta = zero;
				break;
			case ERatioMode.WidthControlsHeight:
				zero.y = GetAnchoredDeltaSize(anchorSize.x / TargetRatio, anchorSize, 1);
				CurrentTransform.sizeDelta = zero;
				break;
			}
		}
	}

	private void UpdateRatioMode(Vector2 anchorSize, float anchorRatio)
	{
		if (anchorSize.x == 0f)
		{
			__RatioMode = ERatioMode.HeightControlsWidth;
		}
		else if (anchorSize.y == 0f)
		{
			__RatioMode = ERatioMode.WidthControlsHeight;
		}
		else if (anchorRatio > TargetRatio)
		{
			__RatioMode = ERatioMode.HeightControlsWidth;
		}
		else if (anchorRatio < TargetRatio)
		{
			__RatioMode = ERatioMode.WidthControlsHeight;
		}
	}

	private float GetAnchoredDeltaSize(float size, Vector2 maxSize, int axis)
	{
		return size - maxSize[axis];
	}

	private bool GetAnchorsSize(out Vector2 anchorSize)
	{
		anchorSize = -Vector2.one;
		RectTransform rectTransform = base.transform.parent as RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		Rect rect = rectTransform.rect;
		anchorSize = CurrentTransform.anchorMax - CurrentTransform.anchorMin;
		anchorSize.Scale(rect.size);
		if (anchorSize.x * anchorSize.y < 0f)
		{
			return false;
		}
		return true;
	}

	public void SetLayoutHorizontal()
	{
	}

	public void SetLayoutVertical()
	{
	}
}
