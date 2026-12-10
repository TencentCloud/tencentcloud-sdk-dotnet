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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class ModifyDSPATaskResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DSPA实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DspaId")]
        public string DspaId{ get; set; }

        /// <summary>
        /// 字段扫描结果ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldResultId")]
        public long? FieldResultId{ get; set; }

        /// <summary>
        /// 合规组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceId")]
        public long? ComplianceId{ get; set; }

        /// <summary>
        /// 是否设置为非敏感字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSetNonSensitiveField")]
        public bool? IsSetNonSensitiveField{ get; set; }

        /// <summary>
        /// 调整后新的规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestRuleId")]
        public long? DestRuleId{ get; set; }

        /// <summary>
        /// 调整后新的分类ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestCategoryId")]
        public long? DestCategoryId{ get; set; }

        /// <summary>
        /// 调整后新的分级ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestLevelId")]
        public long? DestLevelId{ get; set; }

        /// <summary>
        /// 调整前的规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcRuleId")]
        public long? SrcRuleId{ get; set; }

        /// <summary>
        /// 调整之前的分类id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcCategoryId")]
        public long? SrcCategoryId{ get; set; }

        /// <summary>
        /// 调整之前的分级id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcLevelId")]
        public long? SrcLevelId{ get; set; }

        /// <summary>
        /// 识别方式
        /// 0-系统识别，1-人工打标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentifyType")]
        public long? IdentifyType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DspaId", this.DspaId);
            this.SetParamSimple(map, prefix + "FieldResultId", this.FieldResultId);
            this.SetParamSimple(map, prefix + "ComplianceId", this.ComplianceId);
            this.SetParamSimple(map, prefix + "IsSetNonSensitiveField", this.IsSetNonSensitiveField);
            this.SetParamSimple(map, prefix + "DestRuleId", this.DestRuleId);
            this.SetParamSimple(map, prefix + "DestCategoryId", this.DestCategoryId);
            this.SetParamSimple(map, prefix + "DestLevelId", this.DestLevelId);
            this.SetParamSimple(map, prefix + "SrcRuleId", this.SrcRuleId);
            this.SetParamSimple(map, prefix + "SrcCategoryId", this.SrcCategoryId);
            this.SetParamSimple(map, prefix + "SrcLevelId", this.SrcLevelId);
            this.SetParamSimple(map, prefix + "IdentifyType", this.IdentifyType);
        }
    }
}

