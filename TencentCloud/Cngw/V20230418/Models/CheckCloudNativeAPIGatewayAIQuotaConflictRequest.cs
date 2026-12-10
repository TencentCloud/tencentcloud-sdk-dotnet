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

    public class CheckCloudNativeAPIGatewayAIQuotaConflictRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>资源类型</p><p>枚举值：</p><ul><li>Consumer： 消费者</li><li>ConsumerGroup： 消费者组 / 组织节点</li><li>ModelService： 模型服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>配额类型</p><p>枚举值：</p><ul><li>RequestCount： 请求数</li><li>TotalToken： 总token</li><li>Cost： 成本</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// <p>配额周期</p><p>枚举值：</p><ul><li>Day： 天</li><li>Week： 周</li><li>Month： 月</li><li>Year： 年</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodUnit")]
        public string PeriodUnit{ get; set; }

        /// <summary>
        /// <p>资源 ID。Consumer 传消费者 ID；ResourceType=ConsumerGroup 时填写组织节点 UUID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>配额子资源类型</p><p>枚举值：</p><ul><li>ModelService： 模型服务</li><li>MCPServer： MCP服务</li><li>MCPTool： MCP工具</li></ul><p>默认值：ModelService</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceType")]
        public string SubResourceType{ get; set; }

        /// <summary>
        /// <p>仅 ResourceType=User 时必填。Each 为每个用户配置独立额度，Specified 为一个指定用户配置独立额度。相同子资源类型、配额类型和周期下，启用的指定用户规则优先。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserScope")]
        public string UserScope{ get; set; }

        /// <summary>
        /// <p>UserScope=Specified 时必填一个用户 ID。UserScope=Each 时省略或传空串。去除首尾 ASCII 空白后长度为 1～128 字节，区分大小写，仅支持英文字母、数字和字符 _、-、.、@。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "PeriodUnit", this.PeriodUnit);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "SubResourceType", this.SubResourceType);
            this.SetParamSimple(map, prefix + "UserScope", this.UserScope);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
        }
    }
}

