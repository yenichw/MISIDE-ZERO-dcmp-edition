Shader "Aihasto/DrawWorld Cutout" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_EmissionMap ("Texture Emission", 2D) = "black" {}
		[HDR] _EmissionColor ("ColorEmission", Vector) = (0,0,0,0)
		_Cutout ("Cutout", Range(0,1)) = 0.5
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	SubShader{
		Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
		LOD 200

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0

		struct Input
		{
			float2 uv_MainTex;
			float2 uv_EmissionMap;
		};

		sampler2D _MainTex;
		sampler2D _EmissionMap;
		float4 _Color;
		float4 _EmissionColor;
		float _Cutout;

		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			clip((float)c.a - _Cutout);
			o.Albedo = c.rgb;
			o.Alpha = c.a;
			o.Emission = _EmissionColor.rgb * tex2D(_EmissionMap, IN.uv_EmissionMap).rgb;
		}
		ENDCG
	}
	Fallback "Transparent/Cutout/Diffuse"
}
