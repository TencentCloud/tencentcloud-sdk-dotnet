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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeRiskCenterAssetViewCFGRiskListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 总条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// 资产视角的配置风险列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public AssetViewCFGRisk[] Data{ get; set; }

        /// <summary>
        /// 状态列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusLists")]
        public FilterDataObject[] StatusLists{ get; set; }

        /// <summary>
        /// 危险等级列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelLists")]
        public FilterDataObject[] LevelLists{ get; set; }

        /// <summary>
        /// 配置名列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFGNameLists")]
        public FilterDataObject[] CFGNameLists{ get; set; }

        /// <summary>
        /// 检查类型列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckTypeLists")]
        public FilterDataObject[] CheckTypeLists{ get; set; }

        /// <summary>
        /// 资产类型列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypeLists")]
        public FilterDataObject[] InstanceTypeLists{ get; set; }

        /// <summary>
        /// 来源列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromLists")]
        public FilterDataObject[] FromLists{ get; set; }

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
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamArrayObj(map, prefix + "StatusLists.", this.StatusLists);
            this.SetParamArrayObj(map, prefix + "LevelLists.", this.LevelLists);
            this.SetParamArrayObj(map, prefix + "CFGNameLists.", this.CFGNameLists);
            this.SetParamArrayObj(map, prefix + "CheckTypeLists.", this.CheckTypeLists);
            this.SetParamArrayObj(map, prefix + "InstanceTypeLists.", this.InstanceTypeLists);
            this.SetParamArrayObj(map, prefix + "FromLists.", this.FromLists);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

