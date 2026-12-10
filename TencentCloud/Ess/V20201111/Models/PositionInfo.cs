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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class PositionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// PDF文件页X坐标位置,以PDF单页左上角为坐标原点，单位是 “点”（Point，简称 pt）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("X")]
        public float? X{ get; set; }

        /// <summary>
        /// PDF文件页Y坐标位置,以PDF单页左上角为坐标原点，单位是 “点”（Point，简称 pt）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Y")]
        public float? Y{ get; set; }

        /// <summary>
        /// 距离X坐标的宽度，用于在PDF文件进行画框，单位是 “点”（Point，简称 pt）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public float? Width{ get; set; }

        /// <summary>
        /// 距离Y坐标的高度，用于在PDF文件进行画框，单位是 “点”（Point，简称 pt）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public float? Height{ get; set; }

        /// <summary>
        /// PDF文件页码索引，此值加1就是对应PDF文件的页码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public long? PageIndex{ get; set; }

        /// <summary>
        /// 系统生成的唯一ID值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 开始位置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Begin")]
        public long? Begin{ get; set; }

        /// <summary>
        /// 结束位置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("End")]
        public long? End{ get; set; }

        /// <summary>
        /// 文档类型，1：pdf，2：doc 文档
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocType")]
        public long? DocType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "X", this.X);
            this.SetParamSimple(map, prefix + "Y", this.Y);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Begin", this.Begin);
            this.SetParamSimple(map, prefix + "End", this.End);
            this.SetParamSimple(map, prefix + "DocType", this.DocType);
        }
    }
}

