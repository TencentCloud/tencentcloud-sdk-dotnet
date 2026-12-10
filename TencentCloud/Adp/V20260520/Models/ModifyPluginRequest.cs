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

    public class ModifyPluginRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>插件id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginId")]
        public string PluginId{ get; set; }

        /// <summary>
        /// <p>插件版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginVersion")]
        public long? PluginVersion{ get; set; }

        /// <summary>
        /// <p>插件基础资料</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Profile")]
        public PluginProfile Profile{ get; set; }

        /// <summary>
        /// <p>插件类型配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public PluginConfig Config{ get; set; }

        /// <summary>
        /// <p>指定需要更新的字段，避免全量覆盖</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateMask")]
        public FieldMask UpdateMask{ get; set; }

        /// <summary>
        /// <p>插件的工具列表，mcp插件不传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolList")]
        public Tool[] ToolList{ get; set; }

        /// <summary>
        /// <p>登录用户主账号(集成商模式必填)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginUin")]
        public string LoginUin{ get; set; }

        /// <summary>
        /// <p>登录用户子账号(集成商模式必填)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSubAccountUin")]
        public string LoginSubAccountUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PluginId", this.PluginId);
            this.SetParamSimple(map, prefix + "PluginVersion", this.PluginVersion);
            this.SetParamObj(map, prefix + "Profile.", this.Profile);
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamObj(map, prefix + "UpdateMask.", this.UpdateMask);
            this.SetParamArrayObj(map, prefix + "ToolList.", this.ToolList);
            this.SetParamSimple(map, prefix + "LoginUin", this.LoginUin);
            this.SetParamSimple(map, prefix + "LoginSubAccountUin", this.LoginSubAccountUin);
        }
    }
}

