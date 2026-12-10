/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class Organ : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 部位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Part")]
        public Part Part{ get; set; }

        /// <summary>
        /// 大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public Size[] Size{ get; set; }

        /// <summary>
        /// 包膜
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Envelope")]
        public BlockInfo Envelope{ get; set; }

        /// <summary>
        /// 边缘
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edge")]
        public BlockInfo Edge{ get; set; }

        /// <summary>
        /// 内部回声
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InnerEcho")]
        public BlockInfo InnerEcho{ get; set; }

        /// <summary>
        /// 腺体
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gland")]
        public BlockInfo Gland{ get; set; }

        /// <summary>
        /// 形状
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Shape")]
        public BlockInfo Shape{ get; set; }

        /// <summary>
        /// 厚度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Thickness")]
        public BlockInfo Thickness{ get; set; }

        /// <summary>
        /// 形态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShapeAttr")]
        public BlockInfo ShapeAttr{ get; set; }

        /// <summary>
        /// 血液cdfi
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CDFI")]
        public BlockInfo CDFI{ get; set; }

        /// <summary>
        /// 描述信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SymDesc")]
        public BlockInfo SymDesc{ get; set; }

        /// <summary>
        /// 大小状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SizeStatus")]
        public BlockInfo SizeStatus{ get; set; }

        /// <summary>
        /// 轮廓
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Outline")]
        public BlockInfo Outline{ get; set; }

        /// <summary>
        /// 结构
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Structure")]
        public BlockInfo Structure{ get; set; }

        /// <summary>
        /// 密度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Density")]
        public BlockInfo Density{ get; set; }

        /// <summary>
        /// 血管
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vas")]
        public BlockInfo Vas{ get; set; }

        /// <summary>
        /// 囊壁
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cysticwall")]
        public BlockInfo Cysticwall{ get; set; }

        /// <summary>
        /// 被膜
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capsule")]
        public BlockInfo Capsule{ get; set; }

        /// <summary>
        /// 峡部厚度
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsthmusThicknese")]
        [System.Obsolete]
        public Size IsthmusThicknese{ get; set; }

        /// <summary>
        /// 内部回声分布
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InnerEchoDistribution")]
        public BlockInfo InnerEchoDistribution{ get; set; }

        /// <summary>
        /// 原文
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Src")]
        public string Src{ get; set; }

        /// <summary>
        /// 原文位置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public long?[] Index{ get; set; }

        /// <summary>
        /// 透声度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Transparent")]
        public BlockInfo Transparent{ get; set; }

        /// <summary>
        /// MRI ADC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MriAdc")]
        public BlockInfo MriAdc{ get; set; }

        /// <summary>
        /// MRI DWI
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MriDwi")]
        public BlockInfo MriDwi{ get; set; }

        /// <summary>
        /// MRI T1信号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MriT1")]
        public BlockInfo MriT1{ get; set; }

        /// <summary>
        /// MRI T2信号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MriT2")]
        public BlockInfo MriT2{ get; set; }

        /// <summary>
        /// CT HU值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CtHu")]
        public BlockInfo CtHu{ get; set; }

        /// <summary>
        /// SUmax值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suvmax")]
        public BlockInfo Suvmax{ get; set; }

        /// <summary>
        /// 代谢情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metabolism")]
        public BlockInfo Metabolism{ get; set; }

        /// <summary>
        /// 放射性摄取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RadioactiveUptake")]
        public BlockInfo RadioactiveUptake{ get; set; }

        /// <summary>
        /// 淋巴结情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LymphEnlargement")]
        public BlockInfo LymphEnlargement{ get; set; }

        /// <summary>
        /// 影像特征
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageFeature")]
        public BlockInfo ImageFeature{ get; set; }

        /// <summary>
        /// 导管
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duct")]
        public BlockInfo Duct{ get; set; }

        /// <summary>
        /// 趋势
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trend")]
        public BlockInfo Trend{ get; set; }

        /// <summary>
        /// 手术情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public BlockInfo Operation{ get; set; }

        /// <summary>
        /// 器官在报告图片中的坐标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Coords")]
        public Coord[] Coords{ get; set; }

        /// <summary>
        /// 峡部厚度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsthmusThickness")]
        public Size IsthmusThickness{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Part.", this.Part);
            this.SetParamArrayObj(map, prefix + "Size.", this.Size);
            this.SetParamObj(map, prefix + "Envelope.", this.Envelope);
            this.SetParamObj(map, prefix + "Edge.", this.Edge);
            this.SetParamObj(map, prefix + "InnerEcho.", this.InnerEcho);
            this.SetParamObj(map, prefix + "Gland.", this.Gland);
            this.SetParamObj(map, prefix + "Shape.", this.Shape);
            this.SetParamObj(map, prefix + "Thickness.", this.Thickness);
            this.SetParamObj(map, prefix + "ShapeAttr.", this.ShapeAttr);
            this.SetParamObj(map, prefix + "CDFI.", this.CDFI);
            this.SetParamObj(map, prefix + "SymDesc.", this.SymDesc);
            this.SetParamObj(map, prefix + "SizeStatus.", this.SizeStatus);
            this.SetParamObj(map, prefix + "Outline.", this.Outline);
            this.SetParamObj(map, prefix + "Structure.", this.Structure);
            this.SetParamObj(map, prefix + "Density.", this.Density);
            this.SetParamObj(map, prefix + "Vas.", this.Vas);
            this.SetParamObj(map, prefix + "Cysticwall.", this.Cysticwall);
            this.SetParamObj(map, prefix + "Capsule.", this.Capsule);
            this.SetParamObj(map, prefix + "IsthmusThicknese.", this.IsthmusThicknese);
            this.SetParamObj(map, prefix + "InnerEchoDistribution.", this.InnerEchoDistribution);
            this.SetParamSimple(map, prefix + "Src", this.Src);
            this.SetParamArraySimple(map, prefix + "Index.", this.Index);
            this.SetParamObj(map, prefix + "Transparent.", this.Transparent);
            this.SetParamObj(map, prefix + "MriAdc.", this.MriAdc);
            this.SetParamObj(map, prefix + "MriDwi.", this.MriDwi);
            this.SetParamObj(map, prefix + "MriT1.", this.MriT1);
            this.SetParamObj(map, prefix + "MriT2.", this.MriT2);
            this.SetParamObj(map, prefix + "CtHu.", this.CtHu);
            this.SetParamObj(map, prefix + "Suvmax.", this.Suvmax);
            this.SetParamObj(map, prefix + "Metabolism.", this.Metabolism);
            this.SetParamObj(map, prefix + "RadioactiveUptake.", this.RadioactiveUptake);
            this.SetParamObj(map, prefix + "LymphEnlargement.", this.LymphEnlargement);
            this.SetParamObj(map, prefix + "ImageFeature.", this.ImageFeature);
            this.SetParamObj(map, prefix + "Duct.", this.Duct);
            this.SetParamObj(map, prefix + "Trend.", this.Trend);
            this.SetParamObj(map, prefix + "Operation.", this.Operation);
            this.SetParamArrayObj(map, prefix + "Coords.", this.Coords);
            this.SetParamObj(map, prefix + "IsthmusThickness.", this.IsthmusThickness);
        }
    }
}

