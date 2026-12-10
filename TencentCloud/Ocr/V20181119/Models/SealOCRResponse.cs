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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class SealOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 印章内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealBody")]
        public string SealBody{ get; set; }

        /// <summary>
        /// 印章坐标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public Rect Location{ get; set; }

        /// <summary>
        /// 其它文本内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherTexts")]
        public string[] OtherTexts{ get; set; }

        /// <summary>
        /// 全部印章信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealInfos")]
        public SealInfo[] SealInfos{ get; set; }

        /// <summary>
        /// 印章类型，表示为：
        /// 圆形印章：0
        /// 椭圆形印章：1
        /// 方形印章：2
        /// 菱形印章：3
        /// 三角形印章：4
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealShape")]
        public string SealShape{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SealBody", this.SealBody);
            this.SetParamObj(map, prefix + "Location.", this.Location);
            this.SetParamArraySimple(map, prefix + "OtherTexts.", this.OtherTexts);
            this.SetParamArrayObj(map, prefix + "SealInfos.", this.SealInfos);
            this.SetParamSimple(map, prefix + "SealShape", this.SealShape);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

