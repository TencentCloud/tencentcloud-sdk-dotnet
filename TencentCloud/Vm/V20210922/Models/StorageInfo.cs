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

namespace TencentCloud.Vm.V20210922.Models
{
    using System.Collections.Generic;

    public class StorageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>类型 可选：<br>URL 资源链接类型<br>COS 腾讯云对象存储类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>资源链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>腾讯云存储桶信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketInfo")]
        public BucketInfo BucketInfo{ get; set; }

        /// <summary>
        /// <p>大模型审核场景下，送审的图片列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrlList")]
        public string[] ImageUrlList{ get; set; }

        /// <summary>
        /// <p>大模型审核场景下，base64编码的审核要求内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextContent")]
        public string TextContent{ get; set; }

        /// <summary>
        /// <p>文章标题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// <p>额外信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extra")]
        public string Extra{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamObj(map, prefix + "BucketInfo.", this.BucketInfo);
            this.SetParamArraySimple(map, prefix + "ImageUrlList.", this.ImageUrlList);
            this.SetParamSimple(map, prefix + "TextContent", this.TextContent);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "Extra", this.Extra);
        }
    }
}

