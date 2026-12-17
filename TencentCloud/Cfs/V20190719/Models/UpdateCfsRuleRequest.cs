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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class UpdateCfsRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>权限组 ID，可通过<a href="https://cloud.tencent.com/document/api/582/38157">DescribeCfsPGroups接口</a>获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PGroupId")]
        public string PGroupId{ get; set; }

        /// <summary>
        /// <p>规则 ID，可通过<a href="https://cloud.tencent.com/document/api/582/38156">DescribeCfsRules</a>接口获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>可以填写单个 IP 或者单个网段，例如 10.1.10.11 或者 10.10.1.0/24。默认来访地址为*表示允许所有。同时需要注意，此处需填写 CVM 的内网 IP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthClientIp")]
        public string AuthClientIp{ get; set; }

        /// <summary>
        /// <p>读写权限, 值为RO、RW；其中 RO 为只读，RW 为读写，不填默认为只读</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RWPermission")]
        public string RWPermission{ get; set; }

        /// <summary>
        /// <p>用户权限，值为all_squash、no_all_squash、root_squash、no_root_squash，默认值为root_squash<br>all_squash：所有访问用户（含 root 用户）都会被映射为匿名用户或用户组。<br>no_all_squash：所有访问用户（含 root 用户）均保持原有的 UID/GID 信息。<br>root_squash：将来访的 root 用户映射为匿名用户或用户组，非 root 用户保持原有的 UID/GID 信息。<br>no_root_squash：与 no_all_squash 效果一致，所有访问用户（含 root 用户）均保持原有的 UID/GID 信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserPermission")]
        public string UserPermission{ get; set; }

        /// <summary>
        /// <p>规则优先级，参数范围1-100。 其中 1 为最高，100为最低，默认值为100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }

        /// <summary>
        /// <p>权限组规则备注说明</p><p>入参限制：1-255个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleDescription")]
        public string RuleDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PGroupId", this.PGroupId);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "AuthClientIp", this.AuthClientIp);
            this.SetParamSimple(map, prefix + "RWPermission", this.RWPermission);
            this.SetParamSimple(map, prefix + "UserPermission", this.UserPermission);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "RuleDescription", this.RuleDescription);
        }
    }
}

