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

    public class ImageSegments : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 截帧时间。
        /// 点播文件：该值为相对于视频偏移时间，单位为秒，例如：0，5，10
        /// 直播流：该值为时间戳，例如：1594650717
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffsetTime")]
        public string OffsetTime{ get; set; }

        /// <summary>
        /// 画面截帧结果详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public ImageResult Result{ get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// 截帧毫秒时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffsetusTime")]
        public string OffsetusTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OffsetTime", this.OffsetTime);
            this.SetParamObj(map, prefix + "Result.", this.Result);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "OffsetusTime", this.OffsetusTime);
        }
    }
}

