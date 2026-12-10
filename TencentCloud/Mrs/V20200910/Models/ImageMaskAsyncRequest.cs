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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class ImageMaskAsyncRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 图片信息,目前只支持传图片base64
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public ImageInfo Image{ get; set; }

        /// <summary>
        /// 图片脱敏选项, 不传默认都脱敏
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaskFlag")]
        public ImageMaskFlags MaskFlag{ get; set; }

        /// <summary>
        /// 是否自动矫正图片方向
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoFixImageDirection")]
        public bool? AutoFixImageDirection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Image.", this.Image);
            this.SetParamObj(map, prefix + "MaskFlag.", this.MaskFlag);
            this.SetParamSimple(map, prefix + "AutoFixImageDirection", this.AutoFixImageDirection);
        }
    }
}

