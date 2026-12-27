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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class ParamInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>参数ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// <p>参数名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>参数值类型：integer（整型）、real（浮点型）、bool（布尔型）、enum（枚举类型）、mutil_enum（枚举类型、支持多选）。<br>当参数类型为integer（整型）、real（浮点型）时，参数的取值范围根据返回值的Max、Min确定；<br>当参数类型为bool（布尔型）时，参数设置值取值范围是true | false；<br>当参数类型为enum（枚举类型）、mutil_enum（多枚举类型）时，参数的取值范围由返回值中的EnumValue确定。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamValueType")]
        public string ParamValueType{ get; set; }

        /// <summary>
        /// <p>参数值 单位。参数没有单位时，该字段返回空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// <p>参数默认值。以字符串形式返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultValue")]
        public string DefaultValue{ get; set; }

        /// <summary>
        /// <p>查询实例参数时返回当前运行值，公式表达式见 Func。查询模板时，固定值参数返回配置值，使用平台默认公式的参数返回空字符串，使用自定义公式的参数返回完整表达式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentValue")]
        public string CurrentValue{ get; set; }

        /// <summary>
        /// <p>数值类型参数允许的最大值。适用于 integer 和 real 类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public float? Max{ get; set; }

        /// <summary>
        /// <p>枚举类型参数的可选值列表。示例为 wal_level 参数的可选值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnumValue")]
        public string[] EnumValue{ get; set; }

        /// <summary>
        /// <p>数值类型参数允许的最小值。适用于 integer 和 real 类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public float? Min{ get; set; }

        /// <summary>
        /// <p>参数中文描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamDescriptionCH")]
        public string ParamDescriptionCH{ get; set; }

        /// <summary>
        /// <p>参数英文描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamDescriptionEN")]
        public string ParamDescriptionEN{ get; set; }

        /// <summary>
        /// <p>参数修改，是否重启生效。（true为需要，false为不需要）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public bool? NeedReboot{ get; set; }

        /// <summary>
        /// <p>参数中文分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassificationCN")]
        public string ClassificationCN{ get; set; }

        /// <summary>
        /// <p>参数英文分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassificationEN")]
        public string ClassificationEN{ get; set; }

        /// <summary>
        /// <p>参数是否与实例规格相关。true 表示相关，false 表示无关。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecRelated")]
        public bool? SpecRelated{ get; set; }

        /// <summary>
        /// <p>是否为重点参数。（true为重点参数，修改是需要重点关注，可能会影响实例性能）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Advanced")]
        public bool? Advanced{ get; set; }

        /// <summary>
        /// <p>参数最后一次修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastModifyTime")]
        public string LastModifyTime{ get; set; }

        /// <summary>
        /// <p>参数主备制约，0：无主备制约关系，1:备机参数值需比主机大，2:主机参数值需比备机大</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandbyRelated")]
        public long? StandbyRelated{ get; set; }

        /// <summary>
        /// <p>参数版本关联信息，内容为相应内核版本下的参数详细信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionRelationSet")]
        public ParamVersionRelation[] VersionRelationSet{ get; set; }

        /// <summary>
        /// <p>参数规格关联信息，内容为相应规格下的参数详细信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecRelationSet")]
        public ParamSpecRelation[] SpecRelationSet{ get; set; }

        /// <summary>
        /// <p>该参数是否支持公式。<code>true</code> 表示支持公式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportFunc")]
        public bool? SupportFunc{ get; set; }

        /// <summary>
        /// <p>该参数当前是否使用公式。<code>true</code> 表示当前使用公式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsFunc")]
        public bool? IsFunc{ get; set; }

        /// <summary>
        /// <p>公式模板。%d 表示可调整的系数，分数的分子和分母各占一个 %d。仅在参数支持公式时返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncPattern")]
        public string FuncPattern{ get; set; }

        /// <summary>
        /// <p>当前使用的公式。采用公式模式且存在当前公式时返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Func")]
        public string Func{ get; set; }

        /// <summary>
        /// <p>平台默认公式的完整表达式，包含默认系数。仅在参数支持公式时返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncPatternArgs")]
        public string FuncPatternArgs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ParamValueType", this.ParamValueType);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "DefaultValue", this.DefaultValue);
            this.SetParamSimple(map, prefix + "CurrentValue", this.CurrentValue);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamArraySimple(map, prefix + "EnumValue.", this.EnumValue);
            this.SetParamSimple(map, prefix + "Min", this.Min);
            this.SetParamSimple(map, prefix + "ParamDescriptionCH", this.ParamDescriptionCH);
            this.SetParamSimple(map, prefix + "ParamDescriptionEN", this.ParamDescriptionEN);
            this.SetParamSimple(map, prefix + "NeedReboot", this.NeedReboot);
            this.SetParamSimple(map, prefix + "ClassificationCN", this.ClassificationCN);
            this.SetParamSimple(map, prefix + "ClassificationEN", this.ClassificationEN);
            this.SetParamSimple(map, prefix + "SpecRelated", this.SpecRelated);
            this.SetParamSimple(map, prefix + "Advanced", this.Advanced);
            this.SetParamSimple(map, prefix + "LastModifyTime", this.LastModifyTime);
            this.SetParamSimple(map, prefix + "StandbyRelated", this.StandbyRelated);
            this.SetParamArrayObj(map, prefix + "VersionRelationSet.", this.VersionRelationSet);
            this.SetParamArrayObj(map, prefix + "SpecRelationSet.", this.SpecRelationSet);
            this.SetParamSimple(map, prefix + "SupportFunc", this.SupportFunc);
            this.SetParamSimple(map, prefix + "IsFunc", this.IsFunc);
            this.SetParamSimple(map, prefix + "FuncPattern", this.FuncPattern);
            this.SetParamSimple(map, prefix + "Func", this.Func);
            this.SetParamSimple(map, prefix + "FuncPatternArgs", this.FuncPatternArgs);
        }
    }
}

