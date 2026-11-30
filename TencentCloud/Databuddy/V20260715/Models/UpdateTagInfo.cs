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
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class UpdateTagInfo : AbstractModel
    {
        
        /// <summary>
        /// 标签ID（必填）；来源：ListTags 返回的 Items[].TagId 或 CreateTags 返回的 TagIds[]
        /// </summary>
        [JsonProperty("TagId")]
        public long? TagId{ get; set; }

        /// <summary>
        /// 标签名称（可选；系统标签 SourceType=1 不可改）
        /// </summary>
        [JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 标签描述（可选）
        /// </summary>
        [JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 管控状态（可选，不传则保持原值不变）；枚举值：1-UNCONTROLLED，2-SYSTEM_CONTROLLED，3-CUSTOMER_CONTROLLED
        /// </summary>
        [JsonProperty("Control")]
        public long? Control{ get; set; }

        /// <summary>
        /// 标签值列表（可选；系统标签 SourceType=1 不可改）；TagValues[].TagValueId 来源：ListTags 返回的 Items[].TagValues[].TagValueId（0 表示新增）
        /// </summary>
        [JsonProperty("TagValues")]
        public UpdateTagValueInfo[] TagValues{ get; set; }

        /// <summary>
        /// 安全规范变更（仅 Type=4 脱敏标签有效）；不传=保持原值；传 SecurityTypes.Values=[]（空数组）=显式清空；传非空=覆盖更新；枚举值：PII/GDPR/HIPAA/PCI-DSS/CCPA/PDPA
        /// </summary>
        [JsonProperty("SecurityTypes")]
        public UpdateSecurityTypes SecurityTypes{ get; set; }

        /// <summary>
        /// 脱敏策略关联变更（仅 Type=4 脱敏标签有效）；不传=保持原关联不动；PolicyId 非空=关联/更换；PolicyId 空字符串=解绑；⚠️ 一个脱敏标签同一时刻只能关联 1 个脱敏策略
        /// </summary>
        [JsonProperty("Policy")]
        public UpdatePolicyAttaching Policy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Control", this.Control);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
            this.SetParamObj(map, prefix + "SecurityTypes.", this.SecurityTypes);
            this.SetParamObj(map, prefix + "Policy.", this.Policy);
        }
    }
}

