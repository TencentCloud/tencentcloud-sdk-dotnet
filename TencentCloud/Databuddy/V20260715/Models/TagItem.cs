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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class TagItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 标签主键ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public string TagId{ get; set; }

        /// <summary>
        /// 标签名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// 标签描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 工作空间：all-跨工作空间，其他值-工作空间隔离
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// 管控状态；枚举值：1-UNCONTROLLED:未管控，2-SYSTEM_CONTROLLED:系统定义已管控，3-CUSTOMER_CONTROLLED:用户自定义已管控
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Control")]
        public long? Control{ get; set; }

        /// <summary>
        /// 创建人腾讯云子账号UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// 最后修改人腾讯云子账号UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// 创建时间（毫秒时间戳）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 更新时间（毫秒时间戳）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// 标签值列表；TagType=4（脱敏标签）时可为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public TagValueItem[] TagValues{ get; set; }

        /// <summary>
        /// 标签类型；枚举值：1-GOVERNANCE_LABEL:治理标签，2-CUSTOM_LABEL:自定义标签，3-PROPERTY_LABEL:属性标签，4-DESENSITIZATION_LABEL:脱敏标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// 标签来源类型：1-系统，2-自定义
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public long? SourceType{ get; set; }

        /// <summary>
        /// 安全规范类型（仅Type=4有效）；枚举值：PII/GDPR/HIPAA/PCI-DSS/CCPA/PDPA
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityTypes")]
        public string[] SecurityTypes{ get; set; }

        /// <summary>
        /// 关联的脱敏策略简要信息（仅Type=4时回填）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaskPolicy")]
        public TagMaskPolicyBrief MaskPolicy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Control", this.Control);
            this.SetParamSimple(map, prefix + "CreateUserUin", this.CreateUserUin);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamArraySimple(map, prefix + "SecurityTypes.", this.SecurityTypes);
            this.SetParamObj(map, prefix + "MaskPolicy.", this.MaskPolicy);
        }
    }
}

