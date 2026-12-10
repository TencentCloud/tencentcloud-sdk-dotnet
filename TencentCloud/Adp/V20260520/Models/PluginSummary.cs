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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class PluginSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>插件配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public PluginConfig Config{ get; set; }

        /// <summary>
        /// <p>是否已配置共享</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public bool? IsShared{ get; set; }

        /// <summary>
        /// <p>插件运营管理信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public PluginOperation Operation{ get; set; }

        /// <summary>
        /// <p>插件id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginId")]
        public string PluginId{ get; set; }

        /// <summary>
        /// <p>插件基础信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Profile")]
        public PluginProfile Profile{ get; set; }

        /// <summary>
        /// <p>插件所属空间 ID；内置插件为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }

        /// <summary>
        /// <p>插件统计信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Statistics")]
        public PluginStatistics Statistics{ get; set; }

        /// <summary>
        /// <p>插件状态，1:可用，2:不可用 </p><p>枚举值：</p><ul><li>1： 可用</li><li>2： 不可用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>工具信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolList")]
        public ToolSummary[] ToolList{ get; set; }

        /// <summary>
        /// <p>用户维度的插件状态信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserState")]
        public PluginUserState UserState{ get; set; }

        /// <summary>
        /// <p>更新时间，Unix时间戳</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamObj(map, prefix + "Operation.", this.Operation);
            this.SetParamSimple(map, prefix + "PluginId", this.PluginId);
            this.SetParamObj(map, prefix + "Profile.", this.Profile);
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
            this.SetParamObj(map, prefix + "Statistics.", this.Statistics);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "ToolList.", this.ToolList);
            this.SetParamObj(map, prefix + "UserState.", this.UserState);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

