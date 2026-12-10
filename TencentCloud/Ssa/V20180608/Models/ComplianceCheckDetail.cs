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

namespace TencentCloud.Ssa.V20180608.Models
{
    using System.Collections.Generic;

    public class ComplianceCheckDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检查项ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 检查项类别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 检查项类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 不通过总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCount")]
        public long? ErrorCount{ get; set; }

        /// <summary>
        /// 检查项英文名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameEn")]
        public string NameEn{ get; set; }

        /// <summary>
        /// 检查项名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckName")]
        public string CheckName{ get; set; }

        /// <summary>
        /// 检查项处置方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// 帮助文档
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Doc")]
        public string Doc{ get; set; }

        /// <summary>
        /// 通过总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SafeCount")]
        public long? SafeCount{ get; set; }

        /// <summary>
        /// 检查项检查内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 是否通过检测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPass")]
        public long? IsPass{ get; set; }

        /// <summary>
        /// 忽略总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IgnoreCount")]
        public long? IgnoreCount{ get; set; }

        /// <summary>
        /// 风险总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCount")]
        public long? RiskCount{ get; set; }

        /// <summary>
        /// 最近一次检测时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCheckTime")]
        public string LastCheckTime{ get; set; }

        /// <summary>
        /// 资产组类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// res_count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResCount")]
        public long? ResCount{ get; set; }

        /// <summary>
        /// 检查项UUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUID")]
        public string UUID{ get; set; }

        /// <summary>
        /// 标准项
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardItem")]
        public string StandardItem{ get; set; }

        /// <summary>
        /// 章节
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Chapter")]
        public string Chapter{ get; set; }

        /// <summary>
        /// 资产类型描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeDesc")]
        public string AssetTypeDesc{ get; set; }

        /// <summary>
        /// 是否忽略
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsIgnore")]
        public ulong? IsIgnore{ get; set; }

        /// <summary>
        /// 风险项
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskItem")]
        public string RiskItem{ get; set; }

        /// <summary>
        /// 合规检查项完整名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "ErrorCount", this.ErrorCount);
            this.SetParamSimple(map, prefix + "NameEn", this.NameEn);
            this.SetParamSimple(map, prefix + "CheckName", this.CheckName);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "Doc", this.Doc);
            this.SetParamSimple(map, prefix + "SafeCount", this.SafeCount);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "IsPass", this.IsPass);
            this.SetParamSimple(map, prefix + "IgnoreCount", this.IgnoreCount);
            this.SetParamSimple(map, prefix + "RiskCount", this.RiskCount);
            this.SetParamSimple(map, prefix + "LastCheckTime", this.LastCheckTime);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "ResCount", this.ResCount);
            this.SetParamSimple(map, prefix + "UUID", this.UUID);
            this.SetParamSimple(map, prefix + "StandardItem", this.StandardItem);
            this.SetParamSimple(map, prefix + "Chapter", this.Chapter);
            this.SetParamSimple(map, prefix + "AssetTypeDesc", this.AssetTypeDesc);
            this.SetParamSimple(map, prefix + "IsIgnore", this.IsIgnore);
            this.SetParamSimple(map, prefix + "RiskItem", this.RiskItem);
            this.SetParamSimple(map, prefix + "Title", this.Title);
        }
    }
}

