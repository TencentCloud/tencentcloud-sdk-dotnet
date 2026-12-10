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

namespace TencentCloud.Chc.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeRacksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 偏移量，默认为0。关于Offset的更进一步介绍请参考 API 简介中的相关小节。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 返回数量，默认为20，最大值为100。关于Limit的更进一步介绍请参考 API 简介中的相关小节。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 过滤条件
        /// 
        /// rack-id
        /// 按照机架id进行过滤。
        /// 类型：String
        /// 必选：否
        /// 
        /// rack-name
        /// 按照机架名称进行过滤。
        /// 类型：String
        /// 必选：否
        /// 
        /// idc-id
        /// 按照机房id进行过滤。
        /// 类型：String
        /// 必选：否
        /// 
        /// idc-unit-id
        /// 按照机房管理单元id过滤
        /// 类型： String
        /// 必选： 否
        /// 
        /// is-power-on
        /// 按照是否开电进行过滤，支持传入 0 和 1。1 代表开电，0 代表关电
        /// 类型： String
        /// 必选： 否
        /// 
        /// hosting-type
        /// 按照托管类型进行过滤。支持传入 CUSTOMER_MIX 代表客户混合，CUSTOMER_ONLY 代表客户独享 ，NOT_INIT 代表未初始化
        /// 类型： String
        /// 必选： 否
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 传入目标服务，返回允许进行此服务的机架列表；可以和Filters一起使用。允许的值：('rackPowerOn', 'rackPowerOff')
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstService")]
        public string DstService{ get; set; }

        /// <summary>
        /// 机架名称关键字实现模糊搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RackName")]
        public string RackName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "DstService", this.DstService);
            this.SetParamSimple(map, prefix + "RackName", this.RackName);
        }
    }
}

