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

    public class Fp2NdItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 手术编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public BaseItem Code{ get; set; }

        /// <summary>
        /// 手术名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public BaseItem Name{ get; set; }

        /// <summary>
        /// 手术开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public BaseItem StartTime{ get; set; }

        /// <summary>
        /// 手术结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public BaseItem EndTime{ get; set; }

        /// <summary>
        /// 手术等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public BaseItem Level{ get; set; }

        /// <summary>
        /// 手术类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public BaseItem Type{ get; set; }

        /// <summary>
        /// 醉愈合方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncisionHealingGrade")]
        public BaseItem IncisionHealingGrade{ get; set; }

        /// <summary>
        /// 麻醉方法
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnesthesiaMethod")]
        public BaseItem AnesthesiaMethod{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Code.", this.Code);
            this.SetParamObj(map, prefix + "Name.", this.Name);
            this.SetParamObj(map, prefix + "StartTime.", this.StartTime);
            this.SetParamObj(map, prefix + "EndTime.", this.EndTime);
            this.SetParamObj(map, prefix + "Level.", this.Level);
            this.SetParamObj(map, prefix + "Type.", this.Type);
            this.SetParamObj(map, prefix + "IncisionHealingGrade.", this.IncisionHealingGrade);
            this.SetParamObj(map, prefix + "AnesthesiaMethod.", this.AnesthesiaMethod);
        }
    }
}

