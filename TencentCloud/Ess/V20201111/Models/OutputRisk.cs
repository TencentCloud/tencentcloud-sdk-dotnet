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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class OutputRisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 合同审查风险结果ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskId")]
        public string RiskId{ get; set; }

        /// <summary>
        /// 风险名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskName")]
        public string RiskName{ get; set; }

        /// <summary>
        /// 风险描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskDescription")]
        public string RiskDescription{ get; set; }

        /// <summary>
        /// 风险等级别名。
        /// 
        /// 等级描述如下：
        /// <ul>
        ///     <li>**HIGH** - 高风险</li> 
        ///     <li>**NORMAL** - 风险</li>   
        /// </ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public string RiskLevel{ get; set; }

        /// <summary>
        /// 风险建议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskAdvice")]
        public string RiskAdvice{ get; set; }

        /// <summary>
        /// 风险评估
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskPresentation")]
        public string[] RiskPresentation{ get; set; }

        /// <summary>
        /// PDF风险原文内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 审查出的PDF段落位置信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Positions")]
        public PositionInfo[] Positions{ get; set; }

        /// <summary>
        /// 是否已修订
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsMark")]
        public bool? IsMark{ get; set; }

        /// <summary>
        /// 是否已忽略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsIgnore")]
        public bool? IsIgnore{ get; set; }

        /// <summary>
        /// 审查依据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskBasis")]
        public string RiskBasis{ get; set; }

        /// <summary>
        /// 风险等级id。1 为最高风险等级，0 为最低风险等级，从[2,n]数字越大风险等级逐渐降低。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevelId")]
        public long? RiskLevelId{ get; set; }

        /// <summary>
        /// 风险标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLabels")]
        public string[] RiskLabels{ get; set; }

        /// <summary>
        /// 风险来源 0:模型标注的风险 1:人工标注的风险
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskOrigin")]
        public long? RiskOrigin{ get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorId")]
        public string CreatorId{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public long? CreatedOn{ get; set; }

        /// <summary>
        /// 风险等级别名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevelAliasName")]
        public string RiskLevelAliasName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RiskId", this.RiskId);
            this.SetParamSimple(map, prefix + "RiskName", this.RiskName);
            this.SetParamSimple(map, prefix + "RiskDescription", this.RiskDescription);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "RiskAdvice", this.RiskAdvice);
            this.SetParamArraySimple(map, prefix + "RiskPresentation.", this.RiskPresentation);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamArrayObj(map, prefix + "Positions.", this.Positions);
            this.SetParamSimple(map, prefix + "IsMark", this.IsMark);
            this.SetParamSimple(map, prefix + "IsIgnore", this.IsIgnore);
            this.SetParamSimple(map, prefix + "RiskBasis", this.RiskBasis);
            this.SetParamSimple(map, prefix + "RiskLevelId", this.RiskLevelId);
            this.SetParamArraySimple(map, prefix + "RiskLabels.", this.RiskLabels);
            this.SetParamSimple(map, prefix + "RiskOrigin", this.RiskOrigin);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "CreatorId", this.CreatorId);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "RiskLevelAliasName", this.RiskLevelAliasName);
        }
    }
}

