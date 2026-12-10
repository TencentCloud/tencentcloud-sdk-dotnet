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

namespace TencentCloud.Ctem.V20231128.Models
{
    using System.Collections.Generic;

    public class CreateHttpRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 企业Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerId")]
        public long? CustomerId{ get; set; }

        /// <summary>
        /// Url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// 子公司
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnterpriseUid")]
        public string EnterpriseUid{ get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 报文长度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentLength")]
        public long? ContentLength{ get; set; }

        /// <summary>
        /// 报文内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 缩略图Url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScreenshotUrl")]
        public string ScreenshotUrl{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }

        /// <summary>
        /// 状态码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public long? Code{ get; set; }

        /// <summary>
        /// 解析的IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// 证书信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ssl")]
        public string Ssl{ get; set; }

        /// <summary>
        /// ssl证书过期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslExpiredTime")]
        public string SslExpiredTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CustomerId", this.CustomerId);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "EnterpriseUid", this.EnterpriseUid);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "ContentLength", this.ContentLength);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "ScreenshotUrl", this.ScreenshotUrl);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Ssl", this.Ssl);
            this.SetParamSimple(map, prefix + "SslExpiredTime", this.SslExpiredTime);
        }
    }
}

