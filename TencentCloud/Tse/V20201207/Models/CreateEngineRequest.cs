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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class CreateEngineRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>引擎类型。参考值：</p><ul><li>zookeeper</li><li>nacos</li><li>consul</li><li>apollo</li><li>eureka</li><li>polaris</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineType")]
        public string EngineType{ get; set; }

        /// <summary>
        /// <p>引擎的开源版本。每种引擎支持的开源版本不同，请参考产品文档或者控制台购买页</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineVersion")]
        public string EngineVersion{ get; set; }

        /// <summary>
        /// <p>引擎的产品版本。参考值：</p><ul><li>STANDARD： 标准版</li><li>PROFESSIONAL: 专业版（Zookeeper）/企业版（PolarisMesh）</li></ul><p>引擎各版本及可选择的规格、节点数说明：<br>apollo - STANDARD版本<br>规格列表：1C2G、2C4G、4C8G、8C16G、16C32G<br>节点数：1，2，3，4，5</p><p>eureka - STANDARD版本<br>规格列表：1C2G、2C4G、4C8G、8C16G、16C32G<br>节点数：3，4，5</p><p>polarismesh - STANDARD版本<br>规格列表：NUM50、NUM100、NUM200、NUM500、NUM1000、NUM5000、NUM10000、NUM50000</p><p>兼容原spec-xxxxxx形式的规格ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineProductVersion")]
        public string EngineProductVersion{ get; set; }

        /// <summary>
        /// <p>引擎所在地域。参考值说明：<br>中国区 参考值：</p><ul><li>ap-guangzhou：广州</li><li>ap-beijing：北京</li><li>ap-chengdu：成都</li><li>ap-chongqing：重庆</li><li>ap-nanjing：南京</li><li>ap-shanghai：上海</li><li>ap-hongkong：香港</li><li>ap-taipei：台北<br>亚太区 参考值：</li><li>ap-jakarta：雅加达</li><li>ap-singapore：新加坡<br>北美区 参考值</li><li>na-siliconvalley：硅谷</li><li>na-ashburn: 弗吉尼亚<br>金融专区 参考值</li><li>ap-beijing-fsi：北京金融</li><li>ap-shanghai-fsi：上海金融</li><li>ap-shenzhen-fsi：深圳金融</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineRegion")]
        public string EngineRegion{ get; set; }

        /// <summary>
        /// <p>引擎名称。参考值：</p><ul><li>eurek-test</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineName")]
        public string EngineName{ get; set; }

        /// <summary>
        /// <p>付费类型。参考值：</p><ul><li>0：后付费</li><li>1：预付费（接口暂不支持创建预付费实例）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TradeType")]
        public long? TradeType{ get; set; }

        /// <summary>
        /// <p>引擎的节点规格 ID。参见EngineProductVersion字段说明<br>北极星支持的引擎规格ID与节点数对应关系：<br>基础版：<br>spec-c160bas1 500<br>spec-c160bas2 1000<br>spec-c160bas3 2000<br>spec-c160bas4 5000<br>spec-c160bas5 10000<br>spec-c160bas6 20000<br>spec-c160bas7 50000<br>企业版：<br>spec-c160pro50 50<br>spec-c160pro100 100<br>spec-c160pro200 200<br>spec-c160pro500 500<br>spec-c160pro1k 1000<br>spec-c160pro5k 5000<br>spec-c160pro10k 10000<br>spec-c160pro20k 20000<br>spec-c160pro50k 50000<br>开发版：<br>spec-c160dev1 50</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineResourceSpec")]
        public string EngineResourceSpec{ get; set; }

        /// <summary>
        /// <p>引擎的节点数量。参见EngineProductVersion字段说明</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineNodeNum")]
        public long? EngineNodeNum{ get; set; }

        /// <summary>
        /// <p>VPC ID。在 VPC 的子网内分配一个 IP 作为引擎的访问地址。参考值：</p><ul><li>vpc-conz6aix</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网 ID。在 VPC 的子网内分配一个 IP 作为引擎的访问地址。参考值：</p><ul><li>subnet-ahde9me9</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>Apollo 环境配置参数列表。参数说明：<br>如果创建Apollo类型，此参数为必填的环境信息列表，最多可选4个环境。环境信息参数说明：</p><ul><li>Name：环境名。参考值：prod, dev, fat, uat</li><li>EngineResourceSpec：环境内引擎的节点规格ID。参见EngineProductVersion参数说明</li><li>EngineNodeNum：环境内引擎的节点数量。参见EngineProductVersion参数说明，其中prod环境支持的节点数为2，3，4，5</li><li>StorageCapacity：配置存储空间大小，以GB为单位，步长为5.参考值：35</li><li>VpcId：VPC ID。参考值：vpc-conz6aix</li><li>SubnetId：子网 ID。参考值：subnet-ahde9me9</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApolloEnvParams")]
        public ApolloEnvParam[] ApolloEnvParams{ get; set; }

        /// <summary>
        /// <p>引擎的标签列表。用户自定义的key/value形式，无参考值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineTags")]
        public InstanceTagInfo[] EngineTags{ get; set; }

        /// <summary>
        /// <p>引擎的初始账号信息。可设置参数：</p><ul><li>Name：控制台初始用户名</li><li>Password：控制台初始密码</li><li>Token：引擎接口的管理员 Token</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineAdmin")]
        public EngineAdmin EngineAdmin{ get; set; }

        /// <summary>
        /// <p>预付费时长，以月为单位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepaidPeriod")]
        public long? PrepaidPeriod{ get; set; }

        /// <summary>
        /// <p>自动续费标记，仅预付费使用。参考值：</p><ul><li>0：不自动续费</li><li>1：自动续费</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepaidRenewFlag")]
        public long? PrepaidRenewFlag{ get; set; }

        /// <summary>
        /// <p>跨地域部署的引擎地域配置详情<br>zk标准版没有跨地域部署，请不要填写<br>zk专业版跨地域部署开启了固定Leader所在地域，需要满足以下条件</p><ul><li>固定Leader所在地域当前仅支持跨两个地域</li><li>leader地域的副本数必须是3/2 + 1，5/2+1，7/2+1，也就是 2，3，4</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineRegionInfos")]
        public EngineRegionInfo[] EngineRegionInfos{ get; set; }

        /// <summary>
        /// <p>zk标准版请填CLOUD_PREMIUM，zk标准版无法选择磁盘类型和磁盘容量，默认为CLOUD_PREMIUM<br>zk专业版可以为：CLOUD_SSD,CLOUD_SSD_PLUS,CLOUD_PREMIUM</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>zk标准版请填50，zk标准版无法选择磁盘类型和磁盘容量，磁盘容量默认为50</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageCapacity")]
        public long? StorageCapacity{ get; set; }

        /// <summary>
        /// <p>zk专业版至多有两个盘，且磁盘的容量在50-3200之间<br>如果只有一个磁盘，storageCapacity与storageOption里面的capacity应该一致</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageOption")]
        public StorageOption[] StorageOption{ get; set; }

        /// <summary>
        /// <p>ZK引擎实例，可用区分布约束，STRICT:强约束，PERMISSIVE: 弱约束</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffinityConstraint")]
        public string AffinityConstraint{ get; set; }

        /// <summary>
        /// <p>指定zone id列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public long?[] ZoneIds{ get; set; }

        /// <summary>
        /// <p>地域特殊标签，用于区分相同地域，不通的业务属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineRegionTag")]
        public string EngineRegionTag{ get; set; }

        /// <summary>
        /// <p>Zookeeper 环境配置参数列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZooKeeperConfigInfoList")]
        public ZooKeeperConfigInfo[] ZooKeeperConfigInfoList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EngineType", this.EngineType);
            this.SetParamSimple(map, prefix + "EngineVersion", this.EngineVersion);
            this.SetParamSimple(map, prefix + "EngineProductVersion", this.EngineProductVersion);
            this.SetParamSimple(map, prefix + "EngineRegion", this.EngineRegion);
            this.SetParamSimple(map, prefix + "EngineName", this.EngineName);
            this.SetParamSimple(map, prefix + "TradeType", this.TradeType);
            this.SetParamSimple(map, prefix + "EngineResourceSpec", this.EngineResourceSpec);
            this.SetParamSimple(map, prefix + "EngineNodeNum", this.EngineNodeNum);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "ApolloEnvParams.", this.ApolloEnvParams);
            this.SetParamArrayObj(map, prefix + "EngineTags.", this.EngineTags);
            this.SetParamObj(map, prefix + "EngineAdmin.", this.EngineAdmin);
            this.SetParamSimple(map, prefix + "PrepaidPeriod", this.PrepaidPeriod);
            this.SetParamSimple(map, prefix + "PrepaidRenewFlag", this.PrepaidRenewFlag);
            this.SetParamArrayObj(map, prefix + "EngineRegionInfos.", this.EngineRegionInfos);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "StorageCapacity", this.StorageCapacity);
            this.SetParamArrayObj(map, prefix + "StorageOption.", this.StorageOption);
            this.SetParamSimple(map, prefix + "AffinityConstraint", this.AffinityConstraint);
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
            this.SetParamSimple(map, prefix + "EngineRegionTag", this.EngineRegionTag);
            this.SetParamArrayObj(map, prefix + "ZooKeeperConfigInfoList.", this.ZooKeeperConfigInfoList);
        }
    }
}

