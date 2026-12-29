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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class VoiceConversationADPConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ADP 应用密钥 AppKey。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppKey")]
        public string AppKey{ get; set; }

        /// <summary>
        /// <p>ADP 对话端请求地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>支持在对话的过程中传入指定模型， 同一个 ConversationId 下传入不同的模型名称可以保持上下文之间的关联。<br>空=跟随应用配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>角色指令（提示词）, 为空时使用应用配置默认设定，填写时取当前值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemRole")]
        public string SystemRole{ get; set; }

        /// <summary>
        /// <p>用户 ID（外部输入，建议唯一，标识当前接入会话的用户，在应用中作为 API 参数 VisitorBizId 的值，可以在应用中被引用）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// <p>用户名（外部输入，在应用中作为 API 参数 VisitorUserAccount 的值，可以在应用中被引用）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>会话 ID，用于标识一个会话（外部系统提供，建议不同的用户端会话传入不同的ConversationId，否则同一个应用下的不同用户的消息记录会串掉）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConversationId")]
        public string ConversationId{ get; set; }

        /// <summary>
        /// <p>是否开启联网搜索。<br>取值范围：<br>空字符串：跟随应用配置<br>enable：打开联网搜索<br>disable：关闭联网搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchNetwork")]
        public string SearchNetwork{ get; set; }

        /// <summary>
        /// <p>是否开启工作流。<br>取值范围：<br>空字符串：跟随应用配置（页面无配置工作流开关的入口，默认是开启）<br>enable：开启工作流<br>disable：关闭工作流</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowStatus")]
        public string WorkflowStatus{ get; set; }

        /// <summary>
        /// <p>是否开启流式传输。<br>取值范围：<br>空字符串：跟随应用配置<br>enable：流式传输<br>disable：非流式传输</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stream")]
        public string Stream{ get; set; }

        /// <summary>
        /// <p>流式回复频率控制：控制应用回包频率。该值表示应用每积攒多少字符向调用方回包一次，值越小回包越频繁（体验上越流畅，但流量开销也越大）。当不传值或者为 0 时以系统配置为准。<br>业务限制最大值1000，建议最大值100。<br>注意：<br>该设置项也不会加快大模型输出的时间，只是改变了向调用方回包的频率。因此如果设置很大，则会出现很长时间没有回包的现象。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamingThrottle")]
        public ulong? StreamingThrottle{ get; set; }

        /// <summary>
        /// <p>是否开启多意图。默认false。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMultiIntent")]
        public bool? EnableMultiIntent{ get; set; }

        /// <summary>
        /// <p>自定义变量信息。<br>注意：<br>自定义变量对应的是应用配置中的 API 参数，如果应用配置中的参数名称是 API.xxx，在请求中的格式就是：&quot;xxx&quot;:&quot;value&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomVariables")]
        public KeyValueItem[] CustomVariables{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppKey", this.AppKey);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "SystemRole", this.SystemRole);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "ConversationId", this.ConversationId);
            this.SetParamSimple(map, prefix + "SearchNetwork", this.SearchNetwork);
            this.SetParamSimple(map, prefix + "WorkflowStatus", this.WorkflowStatus);
            this.SetParamSimple(map, prefix + "Stream", this.Stream);
            this.SetParamSimple(map, prefix + "StreamingThrottle", this.StreamingThrottle);
            this.SetParamSimple(map, prefix + "EnableMultiIntent", this.EnableMultiIntent);
            this.SetParamArrayObj(map, prefix + "CustomVariables.", this.CustomVariables);
        }
    }
}

