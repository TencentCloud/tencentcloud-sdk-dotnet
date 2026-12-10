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

    public class EyeItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>左眼</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Left")]
        public EyeChildItem Left{ get; set; }

        /// <summary>
        /// <p>右眼</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Right")]
        public EyeChildItem Right{ get; set; }

        /// <summary>
        /// <p>瞳距</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pd")]
        public BaseItem2 Pd{ get; set; }

        /// <summary>
        /// <p>右眼平均后结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RightFinal")]
        public EyeFinalItem RightFinal{ get; set; }

        /// <summary>
        /// <p>左眼平均后结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftFinal")]
        public EyeFinalItem LeftFinal{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Left.", this.Left);
            this.SetParamObj(map, prefix + "Right.", this.Right);
            this.SetParamObj(map, prefix + "Pd.", this.Pd);
            this.SetParamObj(map, prefix + "RightFinal.", this.RightFinal);
            this.SetParamObj(map, prefix + "LeftFinal.", this.LeftFinal);
        }
    }
}

