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

    public class AvatarImageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数字人原始缩放系数。数字人展示大小=原始大小*缩放系数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginZoom")]
        public float? OriginZoom{ get; set; }

        /// <summary>
        /// 数字人KEY。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvatarKey")]
        public string AvatarKey{ get; set; }

        /// <summary>
        /// 分辨率。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OriginZoom", this.OriginZoom);
            this.SetParamSimple(map, prefix + "AvatarKey", this.AvatarKey);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
        }
    }
}

