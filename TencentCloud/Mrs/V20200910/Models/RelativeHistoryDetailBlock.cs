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

    public class RelativeHistoryDetailBlock : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 关系
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Relation")]
        public string Relation{ get; set; }

        /// <summary>
        /// 死亡时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOfDeath")]
        public string TimeOfDeath{ get; set; }

        /// <summary>
        /// 时间类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeType")]
        public string TimeType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Relation", this.Relation);
            this.SetParamSimple(map, prefix + "TimeOfDeath", this.TimeOfDeath);
            this.SetParamSimple(map, prefix + "TimeType", this.TimeType);
        }
    }
}

