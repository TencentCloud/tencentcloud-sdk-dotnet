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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class UpdateRoleConfigurationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>空间 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>权限配置 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleConfigurationId")]
        public string RoleConfigurationId{ get; set; }

        /// <summary>
        /// <p>新的权限配置描述。  长度：最大 1024 个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewDescription")]
        public string NewDescription{ get; set; }

        /// <summary>
        /// <p>新的会话持续时间。  CIC 用户使用权限配置访问集团账号目标账号时，会话最多保持的时间。  单位：秒。  取值范围：900-43200（15 分钟-12 小时）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewSessionDuration")]
        public long? NewSessionDuration{ get; set; }

        /// <summary>
        /// <p>新的初始访问页面。  CIC 用户使用权限配置访问集团账号目标账号时，初始访问的页面地址。  该页面必须是腾讯云控制台页面。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewRelayState")]
        public string NewRelayState{ get; set; }

        /// <summary>
        /// <p>true=保存并应用（立即下发）；false/缺省=仅保存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsApply")]
        public bool? IsApply{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "RoleConfigurationId", this.RoleConfigurationId);
            this.SetParamSimple(map, prefix + "NewDescription", this.NewDescription);
            this.SetParamSimple(map, prefix + "NewSessionDuration", this.NewSessionDuration);
            this.SetParamSimple(map, prefix + "NewRelayState", this.NewRelayState);
            this.SetParamSimple(map, prefix + "IsApply", this.IsApply);
        }
    }
}

