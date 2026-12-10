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

    public class CreateCloudNativeAPIGatewayMCPServerRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>展示名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>MCP服务类型</p><p>枚举值：</p><ul><li>MCP： MCP</li><li>Rest2MCP： Rest2MCP</li><li>Database： Database</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerType")]
        public string ServerType{ get; set; }

        /// <summary>
        /// <p>传输协议：StreamableHttp或SSE</p><p>枚举值：</p><ul><li>StreamableHttp： Streamable HTTP</li><li>SSE： Server-Sent Events</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Transport")]
        public string Transport{ get; set; }

        /// <summary>
        /// <p>后端类型</p><p>枚举值：</p><ul><li>MCPRegistry： mcp 注册中心</li><li>Registry： 普通注册中心</li><li>HostIP： 域名或ip</li><li>VirtualMCPServer： 虚拟MCPServer</li><li>DNS： 私有域名</li><li>Kubernetes： Kubernetes服务</li><li>Database： 数据库</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamType")]
        public string UpstreamType{ get; set; }

        /// <summary>
        /// <p>注册中心来源信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamInfo")]
        public AIGWMCPUpstreamInfo UpstreamInfo{ get; set; }

        /// <summary>
        /// <p>会话配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionConfig")]
        public AIGWMCPSessionConfig SessionConfig{ get; set; }

        /// <summary>
        /// <p>超时时间，单位ms，最大60000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// <p>重试次数，最大3次</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryCount")]
        public ulong? RetryCount{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>是否启用健康检查</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHealthCheck")]
        public bool? EnableHealthCheck{ get; set; }

        /// <summary>
        /// <p>健康检查配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheck")]
        public AIGWHealthCheckSetting HealthCheck{ get; set; }

        /// <summary>
        /// <p>是否开启保留原Host功能</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreserveHost")]
        public bool? PreserveHost{ get; set; }

        /// <summary>
        /// <p>日志采集配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public AIGWLogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>服务级参数改写规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamRewriteConfig")]
        public AIGWMCPServerParamRewriteConfig ParamRewriteConfig{ get; set; }

        /// <summary>
        /// <p>Rest2MCP类型服务的响应格式</p><p>枚举值：</p><ul><li>text/event-stream： 流式传输</li><li>application/json： json格式</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseContentType")]
        public string ResponseContentType{ get; set; }

        /// <summary>
        /// <p>数据库映射配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MappingConfig")]
        public AIGWDBMappingConfig MappingConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "ServerType", this.ServerType);
            this.SetParamSimple(map, prefix + "Transport", this.Transport);
            this.SetParamSimple(map, prefix + "UpstreamType", this.UpstreamType);
            this.SetParamObj(map, prefix + "UpstreamInfo.", this.UpstreamInfo);
            this.SetParamObj(map, prefix + "SessionConfig.", this.SessionConfig);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "RetryCount", this.RetryCount);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "EnableHealthCheck", this.EnableHealthCheck);
            this.SetParamObj(map, prefix + "HealthCheck.", this.HealthCheck);
            this.SetParamSimple(map, prefix + "PreserveHost", this.PreserveHost);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamObj(map, prefix + "ParamRewriteConfig.", this.ParamRewriteConfig);
            this.SetParamSimple(map, prefix + "ResponseContentType", this.ResponseContentType);
            this.SetParamObj(map, prefix + "MappingConfig.", this.MappingConfig);
        }
    }
}

