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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeLLMContentSecCheckRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务id，使用哪一套防护策略，就需要传哪一套服务id，模型会检测该服务id下的所有规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>流量类型，是入向流量还是出向流量，入向：1，出向：2；入向和出向必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public ulong? Type{ get; set; }

        /// <summary>
        /// <p>实例id，必传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>要审核的内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>一问一答的对话的id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChatId")]
        public string ChatId{ get; set; }

        /// <summary>
        /// <p>标识用户的id，限速使用，不填，则限速会不生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// <p>token使用量，不填，会采用默认的token计算方法，计算的是模型的消耗，因为该值时在出向方向上添加，即Type=2</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenUsage")]
        public ulong? TokenUsage{ get; set; }

        /// <summary>
        /// <p>图片base64编码后的数据,body大小最大支持10M</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageEncode")]
        public string ImageEncode{ get; set; }

        /// <summary>
        /// <p>tool_call 场景工具名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>tool_call 场景工具参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolArgs")]
        public string ToolArgs{ get; set; }

        /// <summary>
        /// <p>多轮对话的id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>意图检测请求内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentContent")]
        public IntentContent IntentContent{ get; set; }

        /// <summary>
        /// <p>客户端来源IP地址，用于白名单匹配等场景，支持IPv4和IPv6格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIP")]
        public string ClientIP{ get; set; }

        /// <summary>
        /// 多轮历史用户输入，按时间旧到新排列，仅用于提示词注入检测
        /// 入参限制：最多10条，超出保留最新10条；History + Content 拼接后不超过6K字符，超限从最早History开始丢弃
        /// </summary>
        [Newtonsoft.Json.JsonProperty("History")]
        public string[] History{ get; set; }

        /// <summary>
        /// 待检测的URL列表，用于恶意URL检测
        /// 入参限制：最多50个，单个URL长度不超过2048字符，超出截断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Urls")]
        public string[] Urls{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "ChatId", this.ChatId);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "TokenUsage", this.TokenUsage);
            this.SetParamSimple(map, prefix + "ImageEncode", this.ImageEncode);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "ToolArgs", this.ToolArgs);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamObj(map, prefix + "IntentContent.", this.IntentContent);
            this.SetParamSimple(map, prefix + "ClientIP", this.ClientIP);
            this.SetParamArraySimple(map, prefix + "History.", this.History);
            this.SetParamArraySimple(map, prefix + "Urls.", this.Urls);
        }
    }
}

