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

    public class PTNM : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 索引
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public long?[] Index{ get; set; }

        /// <summary>
        /// 原文
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Src")]
        public string Src{ get; set; }

        /// <summary>
        /// 归一化值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// pT
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PT")]
        public string PT{ get; set; }

        /// <summary>
        /// pN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PN")]
        public string PN{ get; set; }

        /// <summary>
        /// pM
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PM")]
        public string PM{ get; set; }

        /// <summary>
        /// 原文对应坐标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Coords")]
        public Coord[] Coords{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Index.", this.Index);
            this.SetParamSimple(map, prefix + "Src", this.Src);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "PT", this.PT);
            this.SetParamSimple(map, prefix + "PN", this.PN);
            this.SetParamSimple(map, prefix + "PM", this.PM);
            this.SetParamArrayObj(map, prefix + "Coords.", this.Coords);
        }
    }
}

