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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWGroupToolItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>MCP Tool所属的MCP Server的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerId")]
        public string ServerId{ get; set; }

        /// <summary>
        /// <p>MCP Tool的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolId")]
        public string ToolId{ get; set; }

        /// <summary>
        /// <p>MCP Tool在分组内的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasName")]
        public string AliasName{ get; set; }

        /// <summary>
        /// <p>MCP Tool在分组里的添加时间</p><p>参数格式：YYYY-MM-DD HH:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>MCP Tool的描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>MCP Tool所属的MCP Server的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerName")]
        public string ServerName{ get; set; }

        /// <summary>
        /// <p>MCP Tool的状态</p><p>枚举值：</p><ul><li>Enable： 启用</li><li>Disable： 禁用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>MCP Tool的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServerId", this.ServerId);
            this.SetParamSimple(map, prefix + "ToolId", this.ToolId);
            this.SetParamSimple(map, prefix + "AliasName", this.AliasName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ServerName", this.ServerName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
        }
    }
}

