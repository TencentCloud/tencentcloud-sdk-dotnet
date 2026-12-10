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

    public class DescribeImagesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 页偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 页大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// 构图方式，可选以下值：horizontal、vertical、square，分别代表以下含义：横图、竖图、方图
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Orientation")]
        public string Orientation{ get; set; }

        /// <summary>
        /// 图片类型，可选以下值：照片、插画
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageSenseType")]
        public string ImageSenseType{ get; set; }

        /// <summary>
        /// 分层图库id数组，可选以下数值：1(基础)，2(精选)，3(高级)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LayeredGalleryIds")]
        public long?[] LayeredGalleryIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "Orientation", this.Orientation);
            this.SetParamSimple(map, prefix + "ImageSenseType", this.ImageSenseType);
            this.SetParamArraySimple(map, prefix + "LayeredGalleryIds.", this.LayeredGalleryIds);
        }
    }
}

