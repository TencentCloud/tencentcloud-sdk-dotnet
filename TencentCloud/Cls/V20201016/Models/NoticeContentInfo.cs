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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class NoticeContentInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 通知内容模板标题信息。
        /// 部分通知渠道类型不支持“标题”，请参照[腾讯云控制台页面](https://console.cloud.tencent.com/cls/alarm/notice-template)。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 通知内容模板正文信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 请求头（Request Headers）：在HTTP请求中，请求头包含了客户端向服务器发送的附加信息，如用户代理、授权凭证、期望的响应格式等。
        /// 仅“自定义回调”支持该配置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public string[] Headers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamArraySimple(map, prefix + "Headers.", this.Headers);
        }
    }
}

