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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class AdvanceFilterRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用于过滤日志的字段名。自建 Kubernetes 采集配置中不能为空，且仅允许字母、数字及 _、.、/、@、-。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 过滤规则：0 表示等于，1 表示字段存在，2 表示字段不存在。自建 Kubernetes 采集配置还支持 3，表示不等于。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rule")]
        public ulong? Rule{ get; set; }

        /// <summary>
        /// 过滤匹配值。自建 Kubernetes 采集配置中，Rule 为 0（等于）或 3（不等于）时按此值匹配，允许空字符串；Rule 为 1 或 2 时按字段是否存在过滤，无需传入 Value。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Rule", this.Rule);
            this.SetParamSimple(map, prefix + "Value", this.Value);
        }
    }
}

