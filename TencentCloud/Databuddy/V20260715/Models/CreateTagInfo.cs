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

    public class CreateTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>标签名称（必填，最大长度255）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>标签描述（可选，最大长度1000）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>管控状态（可选，默认为 1 未管控）</p><p>枚举值：</p><ul><li>1：UNCONTROLLED：未管控</li><li>2：SYSTEM_CONTROLLED：系统定义已管控</li><li>3：CUSTOMER_CONTROLLED：用户自定义已管控</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Control")]
        public long? Control{ get; set; }

        /// <summary>
        /// <p>标签值列表（可选）；Type=4（脱敏标签）时非必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public CreateTagValueInfo[] TagValues{ get; set; }

        /// <summary>
        /// <p>标签类型</p><p>枚举值：</p><ul><li>1：治理标签</li><li>2：自定义标签</li><li>3：属性标签</li><li>4：脱敏标签</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>标签来源类型</p><p>枚举值：</p><ul><li>1：系统标签</li><li>2：自定义标签</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public long? SourceType{ get; set; }

        /// <summary>
        /// <p>安全规范类型列表，仅对脱敏标签（Type=4）有效</p><p>枚举值：PII / GDPR / HIPAA / PCI-DSS / CCPA / PDPA</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityTypes")]
        public string[] SecurityTypes{ get; set; }

        /// <summary>
        /// <p>关联的脱敏策略ID（仅当 Type=4 脱敏标签时有效，可空）。空字符串=不关联策略，仅创建标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// <p>关联调用方的工作空间ID（仅当 PolicyId 非空时有效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyBindingWorkspaceId")]
        public string PolicyBindingWorkspaceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Control", this.Control);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamArraySimple(map, prefix + "SecurityTypes.", this.SecurityTypes);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "PolicyBindingWorkspaceId", this.PolicyBindingWorkspaceId);
        }
    }
}

