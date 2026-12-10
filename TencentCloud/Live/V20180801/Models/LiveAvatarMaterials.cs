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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class LiveAvatarMaterials : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>切换场景所需要的参考图</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUri")]
        public string ImageUri{ get; set; }

        /// <summary>
        /// <p>每张参考图的唯一标识，由调用方自己定义，核心作用是后续能定点移除这张图</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>切换场景的类型</p><p>枚举值：</p><ul><li>object： 加手持物或者道具</li><li>garment： 换装</li><li>background： 换背景</li></ul><p>默认值：为空，表示服务端自动识别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public string Kind{ get; set; }

        /// <summary>
        /// <p>切换场景，配合参考图，更好的呈现效果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserText")]
        public string UserText{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageUri", this.ImageUri);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamSimple(map, prefix + "UserText", this.UserText);
        }
    }
}

