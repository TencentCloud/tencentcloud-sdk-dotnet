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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class AgentToolInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>插件id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginId")]
        public string PluginId{ get; set; }

        /// <summary>
        /// <p>插件名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginName")]
        public string PluginName{ get; set; }

        /// <summary>
        /// <p>插件图标url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IconUrl")]
        public string IconUrl{ get; set; }

        /// <summary>
        /// <p>0 自定义插件<br>1 官方插件<br>2 第三方插件 目前用于第三方实现的mcp server</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginType")]
        public ulong? PluginType{ get; set; }

        /// <summary>
        /// <p>工具id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolId")]
        public string ToolId{ get; set; }

        /// <summary>
        /// <p>工具名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>工具描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolDesc")]
        public string ToolDesc{ get; set; }

        /// <summary>
        /// <p>输入参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Inputs")]
        public AgentToolReqParam[] Inputs{ get; set; }

        /// <summary>
        /// <p>输出参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Outputs")]
        public AgentToolRspParam[] Outputs{ get; set; }

        /// <summary>
        /// <p>创建方式，0:服务创建，1:代码创建，2:MCP创建</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateType")]
        public long? CreateType{ get; set; }

        /// <summary>
        /// <p>MCP插件的配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("McpServer")]
        public AgentMCPServerInfo McpServer{ get; set; }

        /// <summary>
        /// <p>该工具是否和知识库绑定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsBindingKnowledge")]
        public bool? IsBindingKnowledge{ get; set; }

        /// <summary>
        /// <p>插件状态，1:可用，2:不可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>header信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public AgentPluginHeader[] Headers{ get; set; }

        /// <summary>
        /// <p>NON_STREAMING: 非流式  STREAMIN: 流式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallingMethod")]
        public string CallingMethod{ get; set; }

        /// <summary>
        /// <p>query信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public AgentPluginQuery[] Query{ get; set; }

        /// <summary>
        /// <p>工具计费状态 0-不计费 1-可用 2-不可用（欠费、无资源等）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinanceStatus")]
        public long? FinanceStatus{ get; set; }

        /// <summary>
        /// <p>工具来源: 0-来自插件，1-来自工作流</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolSource")]
        public ulong? ToolSource{ get; set; }

        /// <summary>
        /// <p>计费状态；0-不计费，1-限时免费，2-官方收费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinanceType")]
        public long? FinanceType{ get; set; }

        /// <summary>
        /// <p>工具高级设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolAdvanceConfig")]
        public ToolAdvanceConfig ToolAdvanceConfig{ get; set; }

        /// <summary>
        /// <p>授权模式； 0-开发者授权；1-使用者授权</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthMode")]
        public long? AuthMode{ get; set; }

        /// <summary>
        /// <p>授权类型; 0-无鉴权；1-APIKey；2-CAM授权；3-Oauth2.0授权；</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public long? AuthType{ get; set; }

        /// <summary>
        /// <p>工具授权配置状态；0：不需要授权，1：需要授权-未配置，2：需要授权-已配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthConfigStatus")]
        public long? AuthConfigStatus{ get; set; }

        /// <summary>
        /// <p>连接器工具 API 类型</p><p>枚举值：</p><ul><li>1： 只读</li><li>2： 写/删除</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolAccessMode")]
        public long? ToolAccessMode{ get; set; }

        /// <summary>
        /// <p>是否禁用该工具</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDisabled")]
        public bool? IsDisabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PluginId", this.PluginId);
            this.SetParamSimple(map, prefix + "PluginName", this.PluginName);
            this.SetParamSimple(map, prefix + "IconUrl", this.IconUrl);
            this.SetParamSimple(map, prefix + "PluginType", this.PluginType);
            this.SetParamSimple(map, prefix + "ToolId", this.ToolId);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "ToolDesc", this.ToolDesc);
            this.SetParamArrayObj(map, prefix + "Inputs.", this.Inputs);
            this.SetParamArrayObj(map, prefix + "Outputs.", this.Outputs);
            this.SetParamSimple(map, prefix + "CreateType", this.CreateType);
            this.SetParamObj(map, prefix + "McpServer.", this.McpServer);
            this.SetParamSimple(map, prefix + "IsBindingKnowledge", this.IsBindingKnowledge);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
            this.SetParamSimple(map, prefix + "CallingMethod", this.CallingMethod);
            this.SetParamArrayObj(map, prefix + "Query.", this.Query);
            this.SetParamSimple(map, prefix + "FinanceStatus", this.FinanceStatus);
            this.SetParamSimple(map, prefix + "ToolSource", this.ToolSource);
            this.SetParamSimple(map, prefix + "FinanceType", this.FinanceType);
            this.SetParamObj(map, prefix + "ToolAdvanceConfig.", this.ToolAdvanceConfig);
            this.SetParamSimple(map, prefix + "AuthMode", this.AuthMode);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamSimple(map, prefix + "AuthConfigStatus", this.AuthConfigStatus);
            this.SetParamSimple(map, prefix + "ToolAccessMode", this.ToolAccessMode);
            this.SetParamSimple(map, prefix + "IsDisabled", this.IsDisabled);
        }
    }
}

