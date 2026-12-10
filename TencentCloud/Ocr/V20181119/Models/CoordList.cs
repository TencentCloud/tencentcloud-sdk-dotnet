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

    public class CoordList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>左上角坐标。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopLeft")]
        public Coord TopLeft{ get; set; }

        /// <summary>
        /// <p>右上角坐标。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopRight")]
        public Coord TopRight{ get; set; }

        /// <summary>
        /// <p>左下角坐标。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BottomLeft")]
        public Coord BottomLeft{ get; set; }

        /// <summary>
        /// <p>右下角坐标。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BottomRight")]
        public Coord BottomRight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "TopLeft.", this.TopLeft);
            this.SetParamObj(map, prefix + "TopRight.", this.TopRight);
            this.SetParamObj(map, prefix + "BottomLeft.", this.BottomLeft);
            this.SetParamObj(map, prefix + "BottomRight.", this.BottomRight);
        }
    }
}

