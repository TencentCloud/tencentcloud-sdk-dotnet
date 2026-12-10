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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class StorageOptionOverview : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CFS存储选项概览信息列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFSOptions")]
        public CFSOptionOverview[] CFSOptions{ get; set; }

        /// <summary>
        /// <p>GooseFS存储选项概览信息列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSOptions")]
        public GooseFSOptionOverview[] GooseFSOptions{ get; set; }

        /// <summary>
        /// <p>GooseFSx存储选项概览信息列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSxOptions")]
        public GooseFSxOptionOverview[] GooseFSxOptions{ get; set; }

        /// <summary>
        /// <p>COS存储选项概览信息列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosOptions")]
        public CosOptionOverview[] CosOptions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "CFSOptions.", this.CFSOptions);
            this.SetParamArrayObj(map, prefix + "GooseFSOptions.", this.GooseFSOptions);
            this.SetParamArrayObj(map, prefix + "GooseFSxOptions.", this.GooseFSxOptions);
            this.SetParamArrayObj(map, prefix + "CosOptions.", this.CosOptions);
        }
    }
}

