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

namespace TencentCloud.Kms.V20190118.Models
{
    using System.Collections.Generic;

    public class GetServiceStatusResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>KMS服务是否开通， true 表示已开通</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceEnabled")]
        public bool? ServiceEnabled{ get; set; }

        /// <summary>
        /// <p>服务不可用类型： 0-未购买，1-正常， 2-欠费停服， 3-资源释放</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvalidType")]
        public long? InvalidType{ get; set; }

        /// <summary>
        /// <p>0-普通版，1-旗舰版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserLevel")]
        public ulong? UserLevel{ get; set; }

        /// <summary>
        /// <p>旗舰版到期时间（Epoch Unix Timestamp）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProExpireTime")]
        public ulong? ProExpireTime{ get; set; }

        /// <summary>
        /// <p>旗舰版是否自动续费：0-不自动续费，1-自动续费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProRenewFlag")]
        public ulong? ProRenewFlag{ get; set; }

        /// <summary>
        /// <p>旗舰版购买记录的唯一性标识。如果未开通旗舰版，则返回值为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProResourceId")]
        public string ProResourceId{ get; set; }

        /// <summary>
        /// <p>是否开通 KMS 托管版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveVSMEnabled")]
        public bool? ExclusiveVSMEnabled{ get; set; }

        /// <summary>
        /// <p>是否开通 KMS 独享版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveHSMEnabled")]
        public bool? ExclusiveHSMEnabled{ get; set; }

        /// <summary>
        /// <p>KMS 订阅信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscriptionInfo")]
        public string SubscriptionInfo{ get; set; }

        /// <summary>
        /// <p>返回KMS用户密钥使用数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmkUserCount")]
        public ulong? CmkUserCount{ get; set; }

        /// <summary>
        /// <p>返回KMS用户密钥规格数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmkLimit")]
        public ulong? CmkLimit{ get; set; }

        /// <summary>
        /// <p>返回独享集群组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveHSMList")]
        public ExclusiveHSM[] ExclusiveHSMList{ get; set; }

        /// <summary>
        /// <p>是否支持数据密钥托管。1:支持，0:不支持。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowedDataKeyHosted")]
        public bool? IsAllowedDataKeyHosted{ get; set; }

        /// <summary>
        /// <p>IsAllowedDataKeyHosted为1时有效，数据密钥的购买额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataKeyLimit")]
        public ulong? DataKeyLimit{ get; set; }

        /// <summary>
        /// <p>IsAllowedDataKeyHosted为1时有效，数据密钥免费额度。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreeDataKeyLimit")]
        public ulong? FreeDataKeyLimit{ get; set; }

        /// <summary>
        /// <p>IsAllowedDataKeyHosted为1时有效，已使用的数据密钥数量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataKeyUsedCount")]
        public ulong? DataKeyUsedCount{ get; set; }

        /// <summary>
        /// <p>同步任务的目标地域信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncTaskList")]
        public DestinationSyncConfig[] SyncTaskList{ get; set; }

        /// <summary>
        /// <p>是否支持同步任务。true:支持，false:不支持。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowedSync")]
        public bool? IsAllowedSync{ get; set; }

        /// <summary>
        /// <p>地域下的QPS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QpsLimit")]
        public ulong? QpsLimit{ get; set; }

        /// <summary>
        /// <p>总的QPS值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QpsTotalLimit")]
        public ulong? QpsTotalLimit{ get; set; }

        /// <summary>
        /// <p>地域下的QPS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionsQps")]
        public RegionQps[] RegionsQps{ get; set; }

        /// <summary>
        /// <p>资源的地域信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceZone")]
        public ulong? ResourceZone{ get; set; }

        /// <summary>
        /// <p>资源的地域可用区信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public ulong? ResourceRegion{ get; set; }

        /// <summary>
        /// <p>多账号开通额度</p><p>单位：个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiAccountLimit")]
        public ulong? MultiAccountLimit{ get; set; }

        /// <summary>
        /// <p>多账号启用个数</p><p>单位：个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiAccountUsedCount")]
        public ulong? MultiAccountUsedCount{ get; set; }

        /// <summary>
        /// <p>根密钥的扩展包数量</p><p>单位：个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmkExtPackCount")]
        public ulong? CmkExtPackCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "ServiceEnabled", this.ServiceEnabled);
            this.SetParamSimple(map, prefix + "InvalidType", this.InvalidType);
            this.SetParamSimple(map, prefix + "UserLevel", this.UserLevel);
            this.SetParamSimple(map, prefix + "ProExpireTime", this.ProExpireTime);
            this.SetParamSimple(map, prefix + "ProRenewFlag", this.ProRenewFlag);
            this.SetParamSimple(map, prefix + "ProResourceId", this.ProResourceId);
            this.SetParamSimple(map, prefix + "ExclusiveVSMEnabled", this.ExclusiveVSMEnabled);
            this.SetParamSimple(map, prefix + "ExclusiveHSMEnabled", this.ExclusiveHSMEnabled);
            this.SetParamSimple(map, prefix + "SubscriptionInfo", this.SubscriptionInfo);
            this.SetParamSimple(map, prefix + "CmkUserCount", this.CmkUserCount);
            this.SetParamSimple(map, prefix + "CmkLimit", this.CmkLimit);
            this.SetParamArrayObj(map, prefix + "ExclusiveHSMList.", this.ExclusiveHSMList);
            this.SetParamSimple(map, prefix + "IsAllowedDataKeyHosted", this.IsAllowedDataKeyHosted);
            this.SetParamSimple(map, prefix + "DataKeyLimit", this.DataKeyLimit);
            this.SetParamSimple(map, prefix + "FreeDataKeyLimit", this.FreeDataKeyLimit);
            this.SetParamSimple(map, prefix + "DataKeyUsedCount", this.DataKeyUsedCount);
            this.SetParamArrayObj(map, prefix + "SyncTaskList.", this.SyncTaskList);
            this.SetParamSimple(map, prefix + "IsAllowedSync", this.IsAllowedSync);
            this.SetParamSimple(map, prefix + "QpsLimit", this.QpsLimit);
            this.SetParamSimple(map, prefix + "QpsTotalLimit", this.QpsTotalLimit);
            this.SetParamArrayObj(map, prefix + "RegionsQps.", this.RegionsQps);
            this.SetParamSimple(map, prefix + "ResourceZone", this.ResourceZone);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "MultiAccountLimit", this.MultiAccountLimit);
            this.SetParamSimple(map, prefix + "MultiAccountUsedCount", this.MultiAccountUsedCount);
            this.SetParamSimple(map, prefix + "CmkExtPackCount", this.CmkExtPackCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

