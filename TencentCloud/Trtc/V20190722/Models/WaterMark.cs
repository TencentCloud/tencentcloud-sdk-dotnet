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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class WaterMark : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 水印类型，0为图片（默认），1为文字，2为时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaterMarkType")]
        public ulong? WaterMarkType{ get; set; }

        /// <summary>
        /// 水印为图片时的参数列表，水印为图片时校验必填。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaterMarkImage")]
        public WaterMarkImage WaterMarkImage{ get; set; }

        /// <summary>
        /// 水印为文字时的参数列表，水印为文字时校验必填。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaterMarkChar")]
        public WaterMarkChar WaterMarkChar{ get; set; }

        /// <summary>
        /// 水印为时间戳时的参数列表，水印为时间戳时校验必填。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaterMarkTimestamp")]
        public WaterMarkTimestamp WaterMarkTimestamp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WaterMarkType", this.WaterMarkType);
            this.SetParamObj(map, prefix + "WaterMarkImage.", this.WaterMarkImage);
            this.SetParamObj(map, prefix + "WaterMarkChar.", this.WaterMarkChar);
            this.SetParamObj(map, prefix + "WaterMarkTimestamp.", this.WaterMarkTimestamp);
        }
    }
}

