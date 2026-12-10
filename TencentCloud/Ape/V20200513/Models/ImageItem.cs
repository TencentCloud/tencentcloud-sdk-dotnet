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

namespace TencentCloud.Ape.V20200513.Models
{
    using System.Collections.Generic;

    public class ImageItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 图片ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public ulong? ImageId{ get; set; }

        /// <summary>
        /// 图片标题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 图片描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 图片预览链接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewUrl")]
        public string PreviewUrl{ get; set; }

        /// <summary>
        /// 图片缩略图
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThumbUrl")]
        public string ThumbUrl{ get; set; }

        /// <summary>
        /// 图片供应商
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vendor")]
        public string Vendor{ get; set; }

        /// <summary>
        /// 图片关键词
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keywords")]
        public string Keywords{ get; set; }

        /// <summary>
        /// 宽
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// 高
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "PreviewUrl", this.PreviewUrl);
            this.SetParamSimple(map, prefix + "ThumbUrl", this.ThumbUrl);
            this.SetParamSimple(map, prefix + "Vendor", this.Vendor);
            this.SetParamSimple(map, prefix + "Keywords", this.Keywords);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
        }
    }
}

