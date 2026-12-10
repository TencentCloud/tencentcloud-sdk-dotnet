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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class AlarmProfileList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 0-不是 1-是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsWebHook")]
        public long? IsWebHook{ get; set; }

        /// <summary>
        /// 接收告警用户数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveUinCount")]
        public long? ReceiveUinCount{ get; set; }

        /// <summary>
        /// 语言
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lang")]
        public string Lang{ get; set; }

        /// <summary>
        /// 模板类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateType")]
        public string TemplateType{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 接收组数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveGroupCount")]
        public long? ReceiveGroupCount{ get; set; }

        /// <summary>
        /// 更新用户的uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUin")]
        public long? UpdateUin{ get; set; }

        /// <summary>
        /// 接收类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveType")]
        public long?[] ReceiveType{ get; set; }

        /// <summary>
        /// 接收用户信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveInfo")]
        public ReceiveInfo[] ReceiveInfo{ get; set; }

        /// <summary>
        /// 更新时间，格式: "yyyy-MM-dd HH:mm:ss"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 模板名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// 发送渠道
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendChannel")]
        public long?[] SendChannel{ get; set; }

        /// <summary>
        /// 模板id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// webhook数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebHookCount")]
        public long? WebHookCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsWebHook", this.IsWebHook);
            this.SetParamSimple(map, prefix + "ReceiveUinCount", this.ReceiveUinCount);
            this.SetParamSimple(map, prefix + "Lang", this.Lang);
            this.SetParamSimple(map, prefix + "TemplateType", this.TemplateType);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "ReceiveGroupCount", this.ReceiveGroupCount);
            this.SetParamSimple(map, prefix + "UpdateUin", this.UpdateUin);
            this.SetParamArraySimple(map, prefix + "ReceiveType.", this.ReceiveType);
            this.SetParamArrayObj(map, prefix + "ReceiveInfo.", this.ReceiveInfo);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamArraySimple(map, prefix + "SendChannel.", this.SendChannel);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "WebHookCount", this.WebHookCount);
        }
    }
}

